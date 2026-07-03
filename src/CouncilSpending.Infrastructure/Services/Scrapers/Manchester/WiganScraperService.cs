using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.Extensions.Logging;
using CouncilSpending.Application.Interfaces;

namespace CouncilSpending.Infrastructure.Services.Scrapers.Manchester;

public class WiganScraperService : ICouncilScraperService
{
    private readonly ILogger<WiganScraperService> _logger;
    private readonly HttpClient _httpClient;
    private readonly IFileParserService _fileParser;
    private const string BaseUrlTemplate = "https://www.wigan.gov.uk/Docs/PDF/Council/Data-Protection-FOI/Open-Data/Open-Data-{0}/Open-Data-M{1:D2}-{2}-{3}-Creditor-Payments-CSV.csv";
    private const string Alternate1UrlTemplate = "https://www.wigan.gov.uk/Docs/PDF/Council/Data-Protection-FOI/Open-Data/Open-Data-{0}/Open-Data-M{1:D2}-{2}-{3}-Creditor-Payments.csv";
    private const string Alternate2UrlTemplate = "https://www.wigan.gov.uk/Docs/PDF/Council/Data-Protection-FOI/Open-Data/Open-Data-{0}/{1}-{2}-Creditor-Payments-CSV.csv"; 
    private const string Alternate3UrlTemplate = "https://www.wigan.gov.uk/Docs/PDF/Council/Data-Protection-FOI/Open-Data/Open-Data-{0}/Open-Data-{1}-{2}-Creditor-Payments.csv"; 
    private const string Alternate4UrlTemplate = "https://www.wigan.gov.uk/Docs/PDF/Council/Data-Protection-FOI/Open-Data/Opendata{0}/Open-Data-Full-Year-{0}-Creditor-Payments.csv"; 

    public WiganScraperService(
        ILogger<WiganScraperService> logger,
        IHttpClientFactory httpClientFactory,
        IFileParserService fileParser)
    {
        _logger = logger;
        _httpClient = httpClientFactory.CreateClient();
        _fileParser = fileParser;
    }

    public bool CanHandle(string councilSlug)
    {
        return councilSlug.Equals("wigan", StringComparison.OrdinalIgnoreCase);
    }

    public async Task<string> ScrapeAsync(
    string month,
    int year,
    CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Starting Wigan scrape for {Month} {Year}", month, year);


            var requestedDate = ParseMonthYear(month, year);

            // The cumulative file grows through the requested month's fiscal
            // year, so start from that FY's newest possible month (capped at
            // today) and walk back - not from today's FY, which finds nothing
            // when backfilling a previous year.
            var requestedFyYear = requestedDate.Month >= 4 ? requestedDate.Year : requestedDate.Year - 1;
            var fyEnd = new DateTime(requestedFyYear + 1, 3, 1);
            var startDate = fyEnd < DateTime.Now ? fyEnd : DateTime.Now;

            string? fullCsvPath = null;
            HttpRequestException? lastException = null;

            for (int monthsBack = 0; monthsBack <= 2; monthsBack++)
            {
                var tryDate = startDate.AddMonths(-monthsBack);
                var (fyYear, tryMonthNum) = GetFinancialYearMonth(tryDate);

                var fyString = $"{fyYear}-{(fyYear + 1).ToString().Substring(2)}";
                var tryMonthName = GetAbbreviatedMonth(tryDate.Month);
                var tryFullMonthName = System.Globalization.CultureInfo.InvariantCulture
                    .DateTimeFormat.GetMonthName(tryDate.Month);
                var tryYear = tryDate.Year;

                var urlsToTry = new List<string>
                {
                    // Current site format: full month name, e.g. Open-Data-M12-March-2026-Creditor-Payments-CSV.csv
                    string.Format(BaseUrlTemplate, fyString, tryMonthNum, tryFullMonthName, tryYear),
                    // The site mixes unpadded and padded fiscal month numbers (M2-May, M08-Nov)
                    $"https://www.wigan.gov.uk/Docs/PDF/Council/Data-Protection-FOI/Open-Data/Open-Data-{fyString}/Open-Data-M{tryMonthNum}-{tryFullMonthName}-{tryYear}-Creditor-Payments-CSV.csv",
                    string.Format(BaseUrlTemplate, fyString, tryMonthNum, tryMonthName, tryYear),
                    string.Format(Alternate1UrlTemplate, fyString, tryMonthNum, tryMonthName, tryYear),
                    string.Format(Alternate2UrlTemplate, fyYear.ToString(), tryMonthName, tryYear),
                    string.Format(Alternate3UrlTemplate, fyString, tryMonthName, tryYear),
                    string.Format(Alternate4UrlTemplate, fyString)
                };

                _logger.LogInformation(
                    "Wigan: Trying M{MonthNum:D2}-{MonthName}-{Year} (attempt {Attempt} of 3)",
                    tryMonthNum, tryFullMonthName, tryYear, monthsBack + 1);

                // Try each URL pattern for this month
                foreach (var url in urlsToTry)
                {
                    try
                    {
                        _logger.LogDebug("Trying URL: {Url}", url);
                        fullCsvPath = await DownloadFileAsync(url, month, year, cancellationToken);
                        _logger.LogInformation("Successfully downloaded from: {Url}", url);
                        break;
                    }
                    catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
                    {
                        lastException = ex;
                        continue;
                    }
                }
                
                // If we found the file, stop trying
                if (fullCsvPath != null)
                {
                    _logger.LogInformation("Found latest Wigan file: M{MonthNum:D2}-{MonthName}-{Year}", 
                        tryMonthNum, tryMonthName, tryYear);
                    break;
                }
            }

            if (fullCsvPath == null)
            {
                throw new InvalidOperationException(
                    $"Could not find any Wigan data file. Tried current month and 2 months back. Latest file may not be published yet.",
                    lastException);
            }

            // Extract the requested month from the cumulative file
            var monthlyCsvPath = await SplitCsvByMonth(fullCsvPath, month, year, cancellationToken);

            // Clean up full CSV
            File.Delete(fullCsvPath);
            _logger.LogInformation("Deleted full CSV file: {Path}", fullCsvPath);

            return monthlyCsvPath;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error scraping Wigan for {Month} {Year}", month, year);
            throw;
        }
    }

    private async Task<string> SplitCsvByMonth(string fullCsvPath, string requestedMonth, int requestedYear, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Splitting CSV by month: {Path}", fullCsvPath);

        var allRows = await _fileParser.ParseFileAsync(fullCsvPath, cancellationToken);
        
        _logger.LogInformation("Total rows parsed from full CSV: {Count}", allRows.Count);

        var transactionsByMonth = new Dictionary<string, List<Dictionary<string, string>>>();
        var ukCulture = new System.Globalization.CultureInfo("en-GB");

        foreach (var row in allRows)
        {
            var dateStr = row.GetValueOrDefault("Date", "");
            
            if (string.IsNullOrWhiteSpace(dateStr))
            {
                _logger.LogWarning("Row has empty Date column, skipping");
                continue;
            }
            
            if (DateTime.TryParse(dateStr, ukCulture, System.Globalization.DateTimeStyles.None, out var date))
            {
                var monthKey = date.ToString("yyyy-MM");
                
                if (!transactionsByMonth.ContainsKey(monthKey))
                {
                    transactionsByMonth[monthKey] = new List<Dictionary<string, string>>();
                    _logger.LogInformation("Found new month: {MonthKey}", monthKey);
                }
                
                transactionsByMonth[monthKey].Add(row);
            }
            else
            {
                _logger.LogWarning("Failed to parse date: '{DateStr}'", dateStr);
            }
        }

        _logger.LogInformation("Found {MonthCount} months in CSV: {Months}", 
            transactionsByMonth.Count, 
            string.Join(", ", transactionsByMonth.Keys.OrderBy(k => k)));
        
        foreach (var kvp in transactionsByMonth)
        {
            _logger.LogInformation("Month {Month}: {Count} transactions", kvp.Key, kvp.Value.Count);
        }

        var targetDate = ParseMonthYear(requestedMonth, requestedYear);
        var targetMonthKey = targetDate.ToString("yyyy-MM");

        if (!transactionsByMonth.ContainsKey(targetMonthKey))
        {
            throw new InvalidOperationException(
                $"No transactions found for {requestedMonth} {requestedYear}. " +
                $"The latest Wigan file contains data for: {string.Join(", ", transactionsByMonth.Keys)}. " +
                $"Requested month may not be published yet.");
        }

        var monthlyRows = transactionsByMonth[targetMonthKey];
        _logger.LogInformation("Creating monthly CSV with {Count} transactions for {Month} {Year}", 
            monthlyRows.Count, requestedMonth, requestedYear);

        var tempDir = Path.Combine(Path.GetTempPath(), "council-spending");
        var monthlyCsvPath = Path.Combine(tempDir, $"wigan-{requestedMonth}-{requestedYear}.csv");

        WriteCsv(monthlyCsvPath, monthlyRows);

        _logger.LogInformation("Monthly CSV created: {Path}, Size: {Size} bytes",
            monthlyCsvPath, new FileInfo(monthlyCsvPath).Length);

        return monthlyCsvPath;
    }

    private void WriteCsv(string filePath, List<Dictionary<string, string>> rows)
    {
        if (rows.Count == 0)
        {
            throw new InvalidOperationException("No rows to write");
        }

        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true
        };

        using var writer = new StreamWriter(filePath);
        using var csv = new CsvWriter(writer, config);

        // Write header
        foreach (var header in rows[0].Keys)
        {
            csv.WriteField(header);
        }
        csv.NextRecord();

        // Write rows
        foreach (var row in rows)
        {
            foreach (var value in row.Values)
            {
                csv.WriteField(value);
            }
            csv.NextRecord();
        }
    }

    private string GetAbbreviatedMonth(int calendarMonthNumber)
    {
        return calendarMonthNumber switch
        {
            1 => "Jan",
            2 => "Feb",
            3 => "Mar",
            4 => "Apr",
            5 => "May",
            6 => "Jun",
            7 => "Jul",
            8 => "Aug",
            9 => "Sep",
            10 => "Oct",
            11 => "Nov",
            12 => "Dec",
            _ => throw new ArgumentException($"Invalid calendar month number: {calendarMonthNumber}")
        };
    }

    private (int fyYear, int monthNum) GetFinancialYearMonth(DateTime date)
    {
        // Wigan uses April-March financial year
        // M01 = April, M02 = May, ... M09 = December, M10 = January, M11 = February, M12 = March
        
        int fyYear;
        int monthNum;

        if (date.Month >= 4) // April-December
        {
            fyYear = date.Year;
            monthNum = date.Month - 3; // April=1, May=2, ... Dec=9
        }
        else // Jan-March
        {
            fyYear = date.Year - 1;
            monthNum = date.Month + 9; // Jan=10, Feb=11, Mar=12
        }

        return (fyYear, monthNum);
    }

    private DateTime ParseMonthYear(string month, int year)
    {
        var monthNumber = month.ToLower() switch
        {
            "january" => 1,
            "february" => 2,
            "march" => 3,
            "april" => 4,
            "may" => 5,
            "june" => 6,
            "july" => 7,
            "august" => 8,
            "september" => 9,
            "october" => 10,
            "november" => 11,
            "december" => 12,
            _ => throw new ArgumentException($"Invalid month: {month}")
        };

        return new DateTime(year, monthNumber, 1);
    }

    private async Task<string> DownloadFileAsync(
        string url,
        string month,
        int year,
        CancellationToken cancellationToken)
    {
        var tempDir = Path.Combine(Path.GetTempPath(), "council-spending");
        Directory.CreateDirectory(tempDir);

        var filename = $"wigan-full-{month}-{year}.csv";
        var localPath = Path.Combine(tempDir, filename);

        _logger.LogInformation("Downloading file from {Url} to {Path}", url, localPath);

        var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");

        var response = await _httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        await using var fileStream = File.Create(localPath);
        await response.Content.CopyToAsync(fileStream, cancellationToken);

        _logger.LogInformation("File downloaded successfully: {Path}, Size: {Size} bytes",
            localPath, new FileInfo(localPath).Length);

        return localPath;
    }
}