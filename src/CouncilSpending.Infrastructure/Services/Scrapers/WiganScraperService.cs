using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.Extensions.Logging;
using CouncilSpending.Application.Interfaces;

namespace CouncilSpending.Infrastructure.Services.Scrapers;

public class WiganScraperService : ICouncilScraperService
{
    private readonly ILogger<WiganScraperService> _logger;
    private readonly HttpClient _httpClient;
    private readonly IFileParserService _fileParser;
    private const string BaseUrlTemplate = "https://www.wigan.gov.uk/Docs/PDF/Council/Data-Protection-FOI/Open-Data/Open-Data-{0}/Open-Data-M{1:D2}-{2}-{3}-Creditor-Payments.csv";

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

            
            var latestMonthName = "Sept";
            var latestMonthNum = 6;  
            var latestFyString = "2025-26";
            var latestYear = 2025;

            var url = string.Format(BaseUrlTemplate, latestFyString, latestMonthNum, latestMonthName, latestYear);

            _logger.LogInformation("Wigan: Requesting {Month} {Year}, but downloading latest file M{MonthNum} ({MonthName}): {Url}", 
                month, year, latestMonthNum, latestMonthName, url);

            var fullCsvPath = await DownloadFileAsync(url, month, year, cancellationToken);

            // Split CSV by month and return the requested month's file
            var monthlyCsvPath = await SplitCsvByMonth(fullCsvPath, month, year, cancellationToken);

            // Delete the full CSV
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

        // Parse the full CSV
        var allRows = await _fileParser.ParseFileAsync(fullCsvPath, cancellationToken);

        // Group transactions by month
        var transactionsByMonth = new Dictionary<string, List<Dictionary<string, string>>>();

        foreach (var row in allRows)
        {
            var dateStr = row.GetValueOrDefault("Date", "");
            if (DateTime.TryParse(dateStr, out var date))
            {
                var monthKey = date.ToString("yyyy-MM");
                
                if (!transactionsByMonth.ContainsKey(monthKey))
                {
                    transactionsByMonth[monthKey] = new List<Dictionary<string, string>>();
                }
                
                transactionsByMonth[monthKey].Add(row);
            }
        }

        _logger.LogInformation("Found {MonthCount} months in CSV", transactionsByMonth.Count);

        // Create CSV for the requested month
        var targetDate = ParseMonthYear(requestedMonth, requestedYear);
        var targetMonthKey = targetDate.ToString("yyyy-MM");

        if (!transactionsByMonth.ContainsKey(targetMonthKey))
        {
            throw new InvalidOperationException($"No transactions found for {requestedMonth} {requestedYear}");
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

    private string GetAbbreviatedMonth(int monthNumber)
    {
        return monthNumber switch
        {
            1 => "Jan",
            2 => "Feb",
            3 => "Mar",
            4 => "April",
            5 => "May",
            6 => "June",
            7 => "July",
            8 => "Aug",
            9 => "Sept",
            10 => "Oct",
            11 => "Nov",
            12 => "Dec",
            _ => throw new ArgumentException($"Invalid month number: {monthNumber}")
        };
    }

    private (int fyYear, int monthNum) GetFinancialYearMonth(DateTime date)
    {
        // UK financial year: April 1 - March 31
        // April 2025 = FY 2025-26, Month 1
        // September 2025 = FY 2025-26, Month 6
        // March 2026 = FY 2025-26, Month 12
        
        int fyYear;
        int monthNum;

        if (date.Month >= 4) // April onwards
        {
            fyYear = date.Year;
            monthNum = date.Month - 3; // April=1, May=2, etc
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