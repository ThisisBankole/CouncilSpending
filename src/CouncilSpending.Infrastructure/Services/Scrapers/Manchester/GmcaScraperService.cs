using HtmlAgilityPack;
using Microsoft.Extensions.Logging;
using CouncilSpending.Application.Interfaces;

namespace CouncilSpending.Infrastructure.Services.Scrapers.Manchester;

public class GmcaScraperService : ICouncilScraperService
{
    private readonly ILogger<GmcaScraperService> _logger;
    private readonly IHttpClientFactory _httpClientFactory;
    private const string BaseUrl = "https://www.greatermanchester-ca.gov.uk/who-we-are/accounts-transparency-and-governance/transparency-reports-finance/";

    public GmcaScraperService(
        ILogger<GmcaScraperService> logger,
        IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _httpClientFactory = httpClientFactory;
    }

    public bool CanHandle(string councilSlug)
    {
        return councilSlug.Equals("gmca", StringComparison.OrdinalIgnoreCase);
    }

    public async Task<string> ScrapeAsync(
        string month,
        int year,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Scraping GMCA for {Month} {Year}", month, year);

            var quarter = GetQuarterFromMonth(month);
            var downloadUrl = await FindDownloadLink(quarter, year, cancellationToken);

            if (downloadUrl == null)
                throw new InvalidOperationException($"Could not find file for {quarter} {year}");

            _logger.LogInformation("Found download URL: {Url}", downloadUrl);

            var fileBytes = await DownloadFileAsync(downloadUrl, cancellationToken);

            var filePath = Path.Combine(Path.GetTempPath(), "council-spending", $"gmca-{quarter}-{year}.csv");
            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

            await File.WriteAllBytesAsync(filePath, fileBytes, cancellationToken);

            _logger.LogInformation("Downloaded CSV: {Path}", filePath);

            return filePath;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error scraping GMCA for {Month} {Year}", month, year);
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

    private (string start, string end) GetQuarterMonths(string quarter)
    {
        return quarter switch
        {
            "Q1" => ("April", "June"),
            "Q2" => ("July", "September"),
            "Q3" => ("October", "December"),
            "Q4" => ("January", "March"),
            _ => throw new ArgumentException($"Invalid quarter: {quarter}")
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

        var shortYear = (year % 100).ToString("D2");
        var nextYear = ((year + 1) % 100).ToString("D2");
        var (startMonth, endMonth) = GetQuarterMonths(quarter);

        _logger.LogInformation("Searching for: {Quarter} {Year} ({Start} to {End})", quarter, year, startMonth, endMonth);

        var links = doc.DocumentNode.SelectNodes("//a[@href]");
        if (links == null) return null;

        foreach (var link in links)
        {
            var href = link.GetAttributeValue("href", "");
            var text = link.InnerText.Trim();
            var title = link.GetAttributeValue("title", "");

            // Match "Q1 25 26" in href or "(April 2025 to June 2025)" in text
            if ((href.Contains($"{quarter.ToLower()}-{shortYear}-{nextYear}", StringComparison.OrdinalIgnoreCase) ||
                href.Contains($"{quarter.ToLower()}-{shortYear}{nextYear}", StringComparison.OrdinalIgnoreCase) ||
                href.Contains($"q{quarter[1]}-", StringComparison.OrdinalIgnoreCase) ||
                (text.Contains(startMonth, StringComparison.OrdinalIgnoreCase) && 
                 text.Contains(endMonth, StringComparison.OrdinalIgnoreCase) &&
                 text.Contains(year.ToString()))) &&
                href.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            {
                var fullUrl = href.StartsWith("http")
                    ? href
                    : $"https://www.greatermanchester-ca.gov.uk{href}";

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