using HtmlAgilityPack;
using Microsoft.Extensions.Logging;
using CouncilSpending.Application.Interfaces;

namespace CouncilSpending.Infrastructure.Services.Scrapers.London;

public class WestminsterScraperService : ICouncilScraperService
{
    private readonly ILogger<WestminsterScraperService> _logger;
    private readonly IHttpClientFactory _httpClientFactory;
    private const string BaseUrl = "https://www.westminster.gov.uk/about-council/transparency/spending-procurement-and-data-transparency/202526";

    public WestminsterScraperService(
        ILogger<WestminsterScraperService> logger,
        IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _httpClientFactory = httpClientFactory;
    }

    public bool CanHandle(string councilSlug)
    {
        return councilSlug.Equals("westminster", StringComparison.OrdinalIgnoreCase);
    }

    public async Task<string> ScrapeAsync(
        string month,
        int year,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Scraping Westminster for {Month} {Year}", month, year);

            var quarter = GetQuarterFromMonth(month);
            var downloadUrl = await FindDownloadLink(quarter, year, cancellationToken);

            if (downloadUrl == null)
                throw new InvalidOperationException($"Could not find file for {quarter} {year}");

            _logger.LogInformation("Found download URL: {Url}", downloadUrl);

            var fileBytes = await DownloadFileAsync(downloadUrl, cancellationToken);

            var filePath = Path.Combine(Path.GetTempPath(), "council-spending", $"westminster-{quarter}-{year}.csv");
            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

            await File.WriteAllBytesAsync(filePath, fileBytes, cancellationToken);

            _logger.LogInformation("Downloaded CSV: {Path}", filePath);

            return filePath;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error scraping Westminster for {Month} {Year}", month, year);
            throw;
        }
    }

    private string GetQuarterFromMonth(string month)
    {
        return month.ToLower() switch
        {
            "april" or "may" or "june" => "Q1",
            "july" or "august" or "september" => "Q2",
            "october" or "november" or "december" => "Q3",
            "january" or "february" or "march" => "Q4",
            _ => throw new ArgumentException($"Invalid month: {month}")
        };
    }

    private async Task<string?> FindDownloadLink(string quarter, int year, CancellationToken cancellationToken)
    {
        using var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");

        var response = await client.GetAsync(BaseUrl, cancellationToken);
        response.EnsureSuccessStatusCode();

        var html = await response.Content.ReadAsStringAsync(cancellationToken);
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        // Q4 (Jan-Mar) belongs to the fiscal year that started the previous
        // calendar year: January 2026 is Q4 of 2025/26
        var fyBase = quarter == "Q4" ? year - 1 : year;
        var shortYear = (fyBase % 100).ToString("D2");
        var nextYear = ((fyBase + 1) % 100).ToString("D2");
        var fyString = $"{shortYear}-{nextYear}";
        var fyStringAlt = $"{shortYear}{nextYear}";
        var fyStringAlt2 = $"{shortYear}:{nextYear}";
        var fyStringSlash = $"{fyBase}/{nextYear}"; // "2025/26" - the current site format

        _logger.LogInformation("Searching for: {Quarter} {FY} or {FYSlash}", quarter, fyString, fyStringSlash);

        var links = doc.DocumentNode.SelectNodes("//a[@href]");
        if (links == null) return null;

        foreach (var link in links)
        {
            var href = link.GetAttributeValue("href", "");
            var text = link.InnerText.Trim();

            // The page also links "Contracts over £5000" and procurement-card
            // files per quarter; only the expenditure dataset belongs here
            if (!text.Contains("Expenditure", StringComparison.OrdinalIgnoreCase))
                continue;

            // Match "Q1 2025/26", "Q1 25 26", "Q1 2025:26" or "Q1 25-26"
            if ((text.Contains(quarter, StringComparison.OrdinalIgnoreCase) &&
                (text.Contains(fyStringSlash, StringComparison.OrdinalIgnoreCase) ||
                 text.Contains(fyString, StringComparison.OrdinalIgnoreCase) ||
                 text.Contains(fyStringAlt, StringComparison.OrdinalIgnoreCase) ||
                 text.Contains(fyStringAlt2, StringComparison.OrdinalIgnoreCase) ||
                 text.Contains($"{shortYear} {nextYear}", StringComparison.OrdinalIgnoreCase))))
            {
                var fullUrl = href.StartsWith("http")
                    ? href
                    : $"https://www.westminster.gov.uk{href}";

                _logger.LogInformation("Found link: {Url}", fullUrl);
                return fullUrl;
            }
        }

        return null;
    }

    private async Task<byte[]> DownloadFileAsync(string url, CancellationToken cancellationToken)
    {
        using var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");

        var response = await client.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsByteArrayAsync(cancellationToken);
    }
}