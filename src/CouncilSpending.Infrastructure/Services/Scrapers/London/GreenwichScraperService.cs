using Microsoft.Extensions.Logging;
using CouncilSpending.Application.Interfaces;
using HtmlAgilityPack;
using OfficeOpenXml;

namespace CouncilSpending.Infrastructure.Services.Scrapers.London;

public class GreenwichScraperService : ICouncilScraperService
{
    private readonly ILogger<GreenwichScraperService> _logger;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IFileParserService _fileParser;
    private const string BaseUrl = "https://www.royalgreenwich.gov.uk/council-and-elections/spending-performance-and-standards/information-council-spending";

    public GreenwichScraperService(
        ILogger<GreenwichScraperService> logger,
        IHttpClientFactory httpClientFactory,
        IFileParserService fileParser)
    {
        _logger = logger;
        _httpClientFactory = httpClientFactory;
        _fileParser = fileParser;
    }

    public bool CanHandle(string councilSlug)
    {
        return councilSlug.Equals("greenwich", StringComparison.OrdinalIgnoreCase);
    }

    public async Task<string> ScrapeAsync(
        string month,
        int year,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Scraping Greenwich for {Month} {Year}", month, year);

            // Determine which quarter the requested month falls into
            var quarter = GetQuarter(month);
            _logger.LogInformation("Month {Month} is in Quarter {Quarter}", month, quarter);

            var downloadUrl = await FindQuarterlyDownloadLink(quarter, year, cancellationToken);

            if (downloadUrl == null)
                throw new InvalidOperationException($"Could not find quarterly file for Q{quarter} {year}");

            _logger.LogInformation("Found download URL: {Url}", downloadUrl);

            var fileBytes = await DownloadFileAsync(downloadUrl, cancellationToken);

            var fullPath = Path.Combine(Path.GetTempPath(), "council-spending", $"greenwich-q{quarter}-{year}.xlsx");
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

            await File.WriteAllBytesAsync(fullPath, fileBytes, cancellationToken);

            _logger.LogInformation("Downloaded quarterly file to: {Path}", fullPath);

            // Split by month and return requested month only
            var monthlyPath = await SplitExcelByMonth(fullPath, month, year, cancellationToken);

            // Delete full quarterly file
            File.Delete(fullPath);
            _logger.LogInformation("Deleted quarterly file: {Path}", fullPath);

            return monthlyPath;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error scraping Greenwich for {Month} {Year}", month, year);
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
        client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0.0.0 Safari/537.36");
        client.DefaultRequestHeaders.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,*/*;q=0.8");
        client.DefaultRequestHeaders.Add("Accept-Language", "en-GB,en;q=0.9");
        client.DefaultRequestHeaders.Add("Referer", "https://www.royalgreenwich.gov.uk/");
        client.DefaultRequestHeaders.Add("DNT", "1");
        client.DefaultRequestHeaders.Add("Connection", "keep-alive");
        client.DefaultRequestHeaders.Add("Upgrade-Insecure-Requests", "1");
        client.DefaultRequestHeaders.Add("Sec-Fetch-Dest", "document");
        client.DefaultRequestHeaders.Add("Sec-Fetch-Mode", "navigate");
        client.DefaultRequestHeaders.Add("Sec-Fetch-Site", "none");

        var response = await client.GetAsync(BaseUrl, cancellationToken);
        response.EnsureSuccessStatusCode();

        var html = await response.Content.ReadAsStringAsync(cancellationToken);
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        // Quarter text patterns
        var quarterText = quarter switch
        {
            1 => "April to June",
            2 => "July to September",
            3 => "October to December",
            4 => "January to March",
            _ => throw new ArgumentException($"Invalid quarter: {quarter}")
        };

        _logger.LogInformation("Searching for: {QuarterText} {Year}", quarterText, year);

        var links = doc.DocumentNode.SelectNodes("//a[@href]");
        if (links == null) return null;

        foreach (var link in links)
        {
            var href = link.GetAttributeValue("href", "");
            
            // Look for text in nested div with class "lgd-documents__name"
            var nameDiv = link.SelectSingleNode(".//div[@class='lgd-documents__name']");
            if (nameDiv == null) continue;

            var text = nameDiv.InnerText.Trim();

            if (text.Contains(quarterText, StringComparison.OrdinalIgnoreCase) &&
                text.Contains(year.ToString()) &&
                href.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
            {
                var fullUrl = href.StartsWith("http") ? href : $"https://www.royalgreenwich.gov.uk{href}";
                _logger.LogInformation("Found link: {Text} -> {Url}", text, fullUrl);
                return fullUrl;
            }
        }

        return null;
    }

    private async Task<string> SplitExcelByMonth(string fullPath, string requestedMonth, int requestedYear, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Splitting Excel by month: {Path}", fullPath);

        var allRows = await _fileParser.ParseFileAsync(fullPath, cancellationToken);
        
        _logger.LogInformation("Total rows parsed from quarterly Excel: {Count}", allRows.Count);

        // Group transactions by month
        var transactionsByMonth = new Dictionary<string, List<Dictionary<string, string>>>();

        foreach (var row in allRows)
        {
            var dateStr = row.GetValueOrDefault("Payment_Date", "").Trim();
            
            if (string.IsNullOrWhiteSpace(dateStr))
            {
                _logger.LogWarning("Row has empty Payment_Date column, skipping");
                continue;
            }
            
            if (DateTime.TryParse(dateStr, new System.Globalization.CultureInfo("en-GB"), System.Globalization.DateTimeStyles.None, out var date))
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

        _logger.LogInformation("Found {MonthCount} months in Excel: {Months}", 
            transactionsByMonth.Count, 
            string.Join(", ", transactionsByMonth.Keys.OrderBy(k => k)));

        var targetDate = ParseMonthYear(requestedMonth, requestedYear);
        var targetMonthKey = targetDate.ToString("yyyy-MM");

        if (!transactionsByMonth.ContainsKey(targetMonthKey))
        {
            throw new InvalidOperationException($"No transactions found for {requestedMonth} {requestedYear}. Available months: {string.Join(", ", transactionsByMonth.Keys)}");
        }

        var monthlyRows = transactionsByMonth[targetMonthKey];
        _logger.LogInformation("Creating monthly Excel with {Count} transactions for {Month} {Year}", 
            monthlyRows.Count, requestedMonth, requestedYear);

        var monthlyPath = Path.Combine(Path.GetTempPath(), "council-spending", $"greenwich-{requestedMonth}-{requestedYear}.xlsx");
        WriteExcel(monthlyPath, monthlyRows);

        _logger.LogInformation("Monthly Excel created: {Path}", monthlyPath);

        return monthlyPath;
    }

    private void WriteExcel(string filePath, List<Dictionary<string, string>> rows)
    {
        if (rows.Count == 0)
            throw new InvalidOperationException("No rows to write");

        using var package = new ExcelPackage();
        var worksheet = package.Workbook.Worksheets.Add("Data");

        var headers = rows[0].Keys.ToList();

        // Write headers
        for (int i = 0; i < headers.Count; i++)
        {
            worksheet.Cells[1, i + 1].Value = headers[i];
        }

        // Write rows
        for (int rowIdx = 0; rowIdx < rows.Count; rowIdx++)
        {
            var row = rows[rowIdx];
            for (int colIdx = 0; colIdx < headers.Count; colIdx++)
            {
                worksheet.Cells[rowIdx + 2, colIdx + 1].Value = row[headers[colIdx]];
            }
        }

        package.SaveAs(new FileInfo(filePath));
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
        client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0.0.0 Safari/537.36");
        client.DefaultRequestHeaders.Add("Accept", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet,*/*");
        client.DefaultRequestHeaders.Add("Accept-Language", "en-GB,en;q=0.9");
        client.DefaultRequestHeaders.Add("Referer", BaseUrl);
        client.DefaultRequestHeaders.Add("DNT", "1");
        client.DefaultRequestHeaders.Add("Connection", "keep-alive");
        client.DefaultRequestHeaders.Add("Sec-Fetch-Dest", "document");
        client.DefaultRequestHeaders.Add("Sec-Fetch-Mode", "navigate");
        client.DefaultRequestHeaders.Add("Sec-Fetch-Site", "same-origin");


        var response = await client.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsByteArrayAsync(cancellationToken);
    }
}