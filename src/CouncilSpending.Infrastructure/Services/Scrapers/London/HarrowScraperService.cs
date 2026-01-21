using Microsoft.Extensions.Logging;
using CouncilSpending.Application.Interfaces;
using HtmlAgilityPack;
using OfficeOpenXml;
using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;

namespace CouncilSpending.Infrastructure.Services.Scrapers.London;

public class HarrowScraperService : ICouncilScraperService
{
    private readonly ILogger<HarrowScraperService> _logger;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IFileParserService _fileParser;
    private const string BaseUrl = "https://www.harrow.gov.uk/downloads/download/12587/council-budgets-and-spending";

    public HarrowScraperService(
        ILogger<HarrowScraperService> logger,
        IHttpClientFactory httpClientFactory,
        IFileParserService fileParser)
    {
        _logger = logger;
        _httpClientFactory = httpClientFactory;
        _fileParser = fileParser;
    }

    public bool CanHandle(string councilSlug)
    {
        return councilSlug.Equals("harrow", StringComparison.OrdinalIgnoreCase);
    }

    public async Task<string> ScrapeAsync(
        string month,
        int year,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Scraping Harrow for {Month} {Year}", month, year);

            var quarter = GetQuarter(month);
            _logger.LogInformation("Month {Month} is in Quarter {Quarter}", month, quarter);

            var downloadUrl = await FindQuarterlyDownloadLink(quarter, year, cancellationToken);

            if (downloadUrl == null)
                throw new InvalidOperationException($"Could not find quarterly file for Q{quarter} {year}");

            _logger.LogInformation("Found download URL: {Url}", downloadUrl);

            var fileBytes = await DownloadFileAsync(downloadUrl, cancellationToken);

            var xlsxPath = Path.Combine(Path.GetTempPath(), "council-spending", $"harrow-q{quarter}-{year}.xlsx");
            Directory.CreateDirectory(Path.GetDirectoryName(xlsxPath)!);

            await File.WriteAllBytesAsync(xlsxPath, fileBytes, cancellationToken);

            _logger.LogInformation("Downloaded quarterly file to: {Path}", xlsxPath);

            // Convert Excel to CSV first
            var csvPath = Path.Combine(Path.GetTempPath(), "council-spending", $"harrow-q{quarter}-{year}.csv");
            ConvertExcelToCsv(xlsxPath, csvPath);

            _logger.LogInformation("Converted to CSV: {Path}", csvPath);

            // Split CSV by month
            var monthlyPath = await SplitCsvByMonth(csvPath, month, year, cancellationToken);

            // Delete temp files
            File.Delete(xlsxPath);
            File.Delete(csvPath);
            _logger.LogInformation("Deleted temp files");

            return monthlyPath;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error scraping Harrow for {Month} {Year}", month, year);
            throw;
        }
    }

    private int GetQuarter(string month)
    {
        return month.ToLower() switch
        {
            "april" or "may" or "june" => 1,
            "july" or "august" or "september" => 2,
            "october" or "november" or "december" => 3,
            "january" or "february" or "march" => 4,
            _ => throw new ArgumentException($"Invalid month: {month}")
        };
    }

  private async Task<string?> FindQuarterlyDownloadLink(int quarter, int year, CancellationToken cancellationToken)
    {
        using var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");

        var response = await client.GetAsync(BaseUrl, cancellationToken);
        response.EnsureSuccessStatusCode();

        var html = await response.Content.ReadAsStringAsync(cancellationToken);
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        var quarterText = quarter switch
        {
            1 => "April - June",
            2 => "July - September",
            3 => "October - December",
            4 => "January - March",
            _ => throw new ArgumentException($"Invalid quarter: {quarter}")
        };
        
        _logger.LogInformation("Searching for: {QuarterText} {Year}", quarterText, year);

        var links = doc.DocumentNode.SelectNodes("//a[@href]");
        if (links == null) return null;

        foreach (var link in links)
        {
            var href = link.GetAttributeValue("href", "");
            
            var headingSpan = link.SelectSingleNode(".//span[@class='download__heading-inner']");
            if (headingSpan == null) continue;

            var text = headingSpan.InnerText.Trim();

            var typeMetaItem = link.SelectSingleNode(".//li[contains(@class, 'download__meta--type')]");
            var fileType = typeMetaItem?.InnerText.Trim();

            _logger.LogInformation("Checking link: '{Text}', Type: {Type}", text, fileType);

         
            if (text.StartsWith("Council Spend", StringComparison.OrdinalIgnoreCase) &&
                text.Contains(quarterText, StringComparison.OrdinalIgnoreCase) &&
                text.Contains(year.ToString()) && 
                fileType == "XLSX")
            {
                var fullUrl = href.StartsWith("http") ? href : $"https://www.harrow.gov.uk{href}";
                _logger.LogInformation("Found link: {Text} -> {Url}", text, fullUrl);
                return fullUrl;
            }
        }

        return null;
    }

    private void ConvertExcelToCsv(string xlsxPath, string csvPath)
    {
        
        
        using var package = new ExcelPackage(new FileInfo(xlsxPath));
        var worksheet = package.Workbook.Worksheets[0];

        using var writer = new StreamWriter(csvPath);
        using var csv = new CsvWriter(writer, new CsvConfiguration(CultureInfo.InvariantCulture));

     
        for (int col = 1; col <= worksheet.Dimension.Columns; col++)
        {
            csv.WriteField(worksheet.Cells[1, col].Value?.ToString() ?? "");
        }
        csv.NextRecord();

     
        int row = 2;
        
        while (row < 1000000)
        {
            var firstCell = worksheet.Cells[row, 1].Value;
            if (firstCell == null)
            {
                bool foundData = false;
                for (int checkRow = row + 1; checkRow <= row + 10; checkRow++)
                {
                    if (worksheet.Cells[checkRow, 1].Value != null)
                    {
                        foundData = true;
                        break;
                    }
                }
                if (!foundData)
                    break;
            }

           
            for (int col = 1; col <= worksheet.Dimension.Columns; col++)
            {
                var cell = worksheet.Cells[row, col];
                
                
                if (col == 7)
                {
                    csv.WriteField(cell.Text); 
                }
                else
                {
                    csv.WriteField(cell.Value?.ToString() ?? "");
                }
            }
            csv.NextRecord();
            row++;
        }

      
    }

    private async Task<string> SplitCsvByMonth(string fullPath, string requestedMonth, int requestedYear, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Splitting CSV by month: {Path}", fullPath);

        var allRows = await _fileParser.ParseFileAsync(fullPath, cancellationToken);
        
        _logger.LogInformation("Total rows parsed: {Count}", allRows.Count);

        if (allRows.Count > 0)
        {
            _logger.LogInformation("CSV Headers: {Headers}", string.Join(", ", allRows[0].Keys));
            _logger.LogInformation("First row date value: '{DateValue}'", allRows[0].GetValueOrDefault("Date incurred - Payment date", "NOT FOUND"));
        }

        var transactionsByMonth = new Dictionary<string, List<Dictionary<string, string>>>();

        foreach (var row in allRows)
        {
            var dateStr = row.GetValueOrDefault("Date incurred - Payment date", "").Trim();
            
            if (string.IsNullOrWhiteSpace(dateStr))
                continue;
            
            if (DateTime.TryParse(dateStr, new CultureInfo("en-GB"), DateTimeStyles.None, out var date))
            {
                var monthKey = date.ToString("yyyy-MM");
                
                if (!transactionsByMonth.ContainsKey(monthKey))
                {
                    transactionsByMonth[monthKey] = new List<Dictionary<string, string>>();
                    _logger.LogInformation("Found new month: {MonthKey}", monthKey);
                }
                
                transactionsByMonth[monthKey].Add(row);
            }
        }

        _logger.LogInformation("Found {MonthCount} months in CSV: {Months}", 
            transactionsByMonth.Count, 
            string.Join(", ", transactionsByMonth.Keys.OrderBy(k => k)));

        var targetDate = ParseMonthYear(requestedMonth, requestedYear);
        var targetMonthKey = targetDate.ToString("yyyy-MM");

        if (!transactionsByMonth.ContainsKey(targetMonthKey))
        {
            throw new InvalidOperationException($"No transactions found for {requestedMonth} {requestedYear}. Available months: {string.Join(", ", transactionsByMonth.Keys)}");
        }

        var monthlyRows = transactionsByMonth[targetMonthKey];
        _logger.LogInformation("Creating monthly CSV with {Count} transactions", monthlyRows.Count);

        var monthlyPath = Path.Combine(Path.GetTempPath(), "council-spending", $"harrow-{requestedMonth}-{requestedYear}.csv");
        WriteCsvFile(monthlyPath, monthlyRows);

        return monthlyPath;
    }

    private void WriteCsvFile(string filePath, List<Dictionary<string, string>> rows)
    {
        if (rows.Count == 0)
            throw new InvalidOperationException("No rows to write");

        using var writer = new StreamWriter(filePath);
        using var csv = new CsvWriter(writer, new CsvConfiguration(CultureInfo.InvariantCulture));

        var headers = rows[0].Keys.ToList();

        foreach (var header in headers)
        {
            csv.WriteField(header);
        }
        csv.NextRecord();

        foreach (var row in rows)
        {
            foreach (var header in headers)
            {
                csv.WriteField(row[header]);
            }
            csv.NextRecord();
        }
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

    private async Task<byte[]> DownloadFileAsync(string url, CancellationToken cancellationToken)
    {
        using var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");

        var response = await client.GetAsync(url, cancellationToken);
        _logger.LogInformation("Download response: Status={Status}, ContentType={ContentType}, Length={Length}",
        response.StatusCode,
        response.Content.Headers.ContentType,
        response.Content.Headers.ContentLength);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsByteArrayAsync(cancellationToken);
    }
}