using System.IO.Compression;
using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using HtmlAgilityPack;
using Microsoft.Extensions.Logging;
using CouncilSpending.Application.Interfaces;

namespace CouncilSpending.Infrastructure.Services.Scrapers.Manchester;

public class TraffordScraperService : ICouncilScraperService
{
    private readonly ILogger<TraffordScraperService> _logger;
    private readonly HttpClient _httpClient;
    private readonly IFileParserService _fileParser;
    // Trafford restructured (2026): per-FY cumulative ZIPs are linked from this
    // page with upload-date path prefixes, so the URL must be discovered by
    // scraping the page rather than constructed.
    private const string PageUrl = "https://www.trafford.gov.uk/council-data-and-democracy/transparency-and-accountability/supplier-spend";

    public TraffordScraperService(
        ILogger<TraffordScraperService> logger,
        IHttpClientFactory httpClientFactory,
        IFileParserService fileParser)
    {
        _logger = logger;
        _httpClient = httpClientFactory.CreateClient();
        _fileParser = fileParser;
    }

    public bool CanHandle(string councilSlug)
    {
        return councilSlug.Equals("trafford", StringComparison.OrdinalIgnoreCase);
    }

    public async Task<string> ScrapeAsync(
        string month,
        int year,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Starting Trafford scrape for {Month} {Year}", month, year);

            var date = ParseMonthYear(month, year);
            var fyString = GetFinancialYearString(date);

            // Find the FY zip link on the supplier-spend page
            var url = await FindZipUrlAsync(fyString, cancellationToken);
            _logger.LogInformation("Trafford URL: {Url}", url);

            var zipPath = await DownloadZipAsync(url, month, year, cancellationToken);
            
            // Extract CSV from ZIP
            var fullCsvPath = ExtractCsvFromZip(zipPath, month, year);

            // Delete ZIP file
            File.Delete(zipPath);
            _logger.LogInformation("Deleted ZIP file: {Path}", zipPath);

            // Split CSV by month and return the requested month's file
            var monthlyCsvPath = await SplitCsvByMonth(fullCsvPath, month, year, cancellationToken);

            // Delete the full CSV
            File.Delete(fullCsvPath);
            _logger.LogInformation("Deleted full CSV file: {Path}", fullCsvPath);

            _logger.LogInformation("Successfully created monthly CSV: {Path}", monthlyCsvPath);

            return monthlyCsvPath;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error scraping Trafford for {Month} {Year}", month, year);
            throw;
        }
    }

    private async Task<string> SplitCsvByMonth(string fullCsvPath, string requestedMonth, int requestedYear, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Splitting CSV by month: {Path}", fullCsvPath);

        
        var allRows = await _fileParser.ParseFileAsync(fullCsvPath, cancellationToken);

       
        var transactionsByMonth = new Dictionary<string, List<Dictionary<string, string>>>();

        foreach (var row in allRows)
        {
            var dateStr = row.GetValueOrDefault("PaymentDate", "");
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
        var monthlyCsvPath = Path.Combine(tempDir, $"trafford-{requestedMonth}-{requestedYear}.csv");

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


        foreach (var header in rows[0].Keys)
        {
            csv.WriteField(header);
        }
        csv.NextRecord();

        
        foreach (var row in rows)
        {
            foreach (var value in row.Values)
            {
                csv.WriteField(value);
            }
            csv.NextRecord();
        }
    }

    private string GetFinancialYearString(DateTime date)
    {
        int fyYear = date.Month >= 4 ? date.Year : date.Year - 1;
        return $"{fyYear}-{(fyYear + 1).ToString().Substring(2)}";
    }

    /// <summary>
    /// Scrapes the supplier-spend page for the ZIP link matching the financial
    /// year. Link filenames are inconsistent about dashes (2025-26 vs 202425),
    /// so matching is done on the digits alone.
    /// </summary>
    private async Task<string> FindZipUrlAsync(string fyString, CancellationToken cancellationToken)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, PageUrl);
        request.Headers.Add("User-Agent", "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0.0.0 Safari/537.36");
        request.Headers.Add("Accept", "text/html,application/xhtml+xml");

        var response = await _httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();
        var html = await response.Content.ReadAsStringAsync(cancellationToken);

        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        // e.g. "2025-26" -> "202526"
        var fyDigits = fyString.Replace("-", "");

        var links = doc.DocumentNode.SelectNodes("//a[@href]") ?? throw new InvalidOperationException("No links found on Trafford supplier spend page");
        foreach (var link in links)
        {
            var href = link.GetAttributeValue("href", "");
            var fileName = href.Split('/').Last().ToLowerInvariant();
            var fileDigitsOnly = new string(fileName.Where(char.IsLetterOrDigit).ToArray());

            if (fileName.EndsWith(".zip")
                && fileName.Contains("supplier-spend")
                && fileDigitsOnly.Contains(fyDigits))
            {
                var url = href.StartsWith("http") ? href : $"https://www.trafford.gov.uk{href}";
                return url;
            }
        }

        throw new InvalidOperationException($"Could not find Trafford supplier spend ZIP for {fyString}");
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

    private async Task<string> DownloadZipAsync(
    string url,
    string month,
    int year,
    CancellationToken cancellationToken)
    {
        var tempDir = Path.Combine(Path.GetTempPath(), "council-spending");
        Directory.CreateDirectory(tempDir);

        var zipPath = Path.Combine(tempDir, $"trafford-{month}-{year}.zip");

        _logger.LogInformation("Downloading ZIP from {Url} to {Path}", url, zipPath);

        var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Add("User-Agent", "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0.0.0 Safari/537.36");
        request.Headers.Add("Accept", "application/zip,application/octet-stream,*/*");
        request.Headers.Add("Accept-Language", "en-GB,en;q=0.9");
        request.Headers.Add("Referer", PageUrl);
        request.Headers.Add("DNT", "1");
        request.Headers.Add("Connection", "keep-alive");
        request.Headers.Add("Sec-Fetch-Dest", "document");
        request.Headers.Add("Sec-Fetch-Mode", "navigate");
        request.Headers.Add("Sec-Fetch-Site", "same-origin");

        var response = await _httpClient.SendAsync(request, cancellationToken);

        // DEBUG: Check what we received
        _logger.LogInformation("Response status: {Status}, Content-Type: {ContentType}, Length: {Length}", 
            response.StatusCode, 
            response.Content.Headers.ContentType,
            response.Content.Headers.ContentLength);

        response.EnsureSuccessStatusCode();

        await using var fileStream = File.Create(zipPath);
        await response.Content.CopyToAsync(fileStream, cancellationToken);

        _logger.LogInformation("ZIP downloaded: {Path}, Size: {Size} bytes",
            zipPath, new FileInfo(zipPath).Length);

        return zipPath;
    }

    private string ExtractCsvFromZip(string zipPath, string month, int year)
    {
        var tempDir = Path.Combine(Path.GetTempPath(), "council-spending");
        var extractDir = Path.Combine(tempDir, $"trafford-extract-{Guid.NewGuid()}");
        Directory.CreateDirectory(extractDir);

        _logger.LogInformation("Extracting ZIP: {ZipPath} to {ExtractDir}", zipPath, extractDir);


        ZipFile.ExtractToDirectory(zipPath, extractDir);

      
        var csvFiles = Directory.GetFiles(extractDir, "*.csv");

        if (csvFiles.Length == 0)
        {
            throw new InvalidOperationException("No CSV file found in ZIP");
        }

        var csvFile = csvFiles.Length == 1 
            ? csvFiles[0] 
            : csvFiles.OrderByDescending(f => new FileInfo(f).Length).First();

        _logger.LogInformation("Found CSV in ZIP: {CsvFile}", Path.GetFileName(csvFile));

      
        var finalPath = Path.Combine(tempDir, $"trafford-full-{month}-{year}.csv");
        File.Move(csvFile, finalPath, overwrite: true);

  
        Directory.Delete(extractDir, recursive: true);

        return finalPath;
    }
}