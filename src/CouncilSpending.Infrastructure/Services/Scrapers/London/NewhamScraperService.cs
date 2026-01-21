using Microsoft.Extensions.Logging;
using CouncilSpending.Application.Interfaces;
using HtmlAgilityPack;

namespace CouncilSpending.Infrastructure.Services.Scrapers.London;

public class NewhamScraperService : ICouncilScraperService
{
    private readonly ILogger<NewhamScraperService> _logger;
    private readonly IHttpClientFactory _httpClientFactory;
    private const string BaseUrl = "https://www.newham.gov.uk/council/council-spending";

    public NewhamScraperService(
        ILogger<NewhamScraperService> logger,
        IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _httpClientFactory = httpClientFactory;
    }

    public bool CanHandle(string councilSlug)
    {
        return councilSlug.Equals("newham", StringComparison.OrdinalIgnoreCase);
    }

    public async Task<string> ScrapeAsync(
    string month,
    int year,
    CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Scraping Newham for {Month} {Year}", month, year);

            var downloadUrl = await FindMonthlyDownloadLink(month, year, cancellationToken);

            if (downloadUrl == null)
                throw new InvalidOperationException($"Could not find file for {month} {year}");

            _logger.LogInformation("Found download URL: {Url}", downloadUrl);

            var fileBytes = await DownloadFileAsync(downloadUrl, cancellationToken);

            var filePath = Path.Combine(Path.GetTempPath(), "council-spending", $"newham-{month}-{year}.csv");
            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

            // File is already CSV - just save it
            await File.WriteAllBytesAsync(filePath, fileBytes, cancellationToken);

            _logger.LogInformation("Downloaded CSV: {Path}", filePath);

            return filePath;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error scraping Newham for {Month} {Year}", month, year);
            throw;
        }
    }

    private async Task<string?> FindMonthlyDownloadLink(string month, int year, CancellationToken cancellationToken)
    {
        using var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");

        var response = await client.GetAsync(BaseUrl, cancellationToken);
        response.EnsureSuccessStatusCode();

        var html = await response.Content.ReadAsStringAsync(cancellationToken);
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        var monthText = month.ToLower(); // "april"

        _logger.LogInformation("Searching for: payments-to-suppliers-{Month}-{Year}-csv", monthText, year);

        var links = doc.DocumentNode.SelectNodes("//a[@href]");
        if (links == null) return null;

        foreach (var link in links)
        {
            var href = link.GetAttributeValue("href", "");

            // Match: payments-to-suppliers-april-2025-csv-
            if (href.Contains("payments-to-suppliers") &&
                href.Contains(monthText) &&
                href.Contains(year.ToString()) &&
                href.Contains("csv"))
            {
                _logger.LogInformation("Found link: {Url}", href);
                return href; // Already absolute URL
            }
        }

        _logger.LogWarning("No link found for {Month} {Year}", month, year);
        return null;
    }

    private async Task<byte[]> DownloadFileAsync(string url, CancellationToken cancellationToken)
    {
        using var client = _httpClientFactory.CreateClient();


        client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0.0.0 Safari/537.36");
        client.DefaultRequestHeaders.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8");
        client.DefaultRequestHeaders.Add("Accept-Language", "en-GB,en;q=0.9,en-US;q=0.8");
        client.DefaultRequestHeaders.Add("Accept-Encoding", "gzip, deflate, br");
        client.DefaultRequestHeaders.Add("Referer", BaseUrl);
        client.DefaultRequestHeaders.Add("Connection", "keep-alive");

        var response = await client.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsByteArrayAsync(cancellationToken);
    }

    private async Task DebugLinks(CancellationToken cancellationToken)
    {
        using var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");

        var response = await client.GetAsync(BaseUrl, cancellationToken);
        var html = await response.Content.ReadAsStringAsync(cancellationToken);
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        _logger.LogInformation("=== ALL LINKS ON PAGE ===");
        var links = doc.DocumentNode.SelectNodes("//a[@href]");
        if (links != null)
        {
            foreach (var link in links)
            {
                var href = link.GetAttributeValue("href", "");
                var text = link.InnerText.Trim();

                if (href.Contains("2025") || text.Contains("2025"))
                {
                    _logger.LogInformation("HREF: {Href}", href);
                    _logger.LogInformation("TEXT: {Text}", text);
                    _logger.LogInformation("---");
                }
            }
        }
        _logger.LogInformation("=== END ===");
    }
}