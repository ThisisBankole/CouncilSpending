using HtmlAgilityPack;
using Microsoft.Extensions.Logging;
using CouncilSpending.Application.Interfaces;

namespace CouncilSpending.Infrastructure.Services.Scrapers.London;

public class SouthwarkScraperService : ICouncilScraperService
{
    private readonly ILogger<SouthwarkScraperService> _logger;
    private readonly IHttpClientFactory _httpClientFactory;
    private const string BaseUrl = "https://www.southwark.gov.uk/about-council/transparency/freedom-information-data-protection-and-open-data/open-data/council";

    public SouthwarkScraperService(
        ILogger<SouthwarkScraperService> logger,
        IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _httpClientFactory = httpClientFactory;
    }

    public bool CanHandle(string councilSlug)
    {
        return councilSlug.Equals("southwark", StringComparison.OrdinalIgnoreCase);
    }

    public async Task<string> ScrapeAsync(
        string month,
        int year,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Scraping Southwark for {Month} {Year}", month, year);

            var downloadUrl = await FindDownloadLink(month, year, cancellationToken);

            if (downloadUrl == null)
                throw new InvalidOperationException($"Could not find file for {month} {year}");

            _logger.LogInformation("Found download URL: {Url}", downloadUrl);

            var fileBytes = await DownloadFileAsync(downloadUrl, cancellationToken);

            var filePath = Path.Combine(Path.GetTempPath(), "council-spending", $"southwark-{month}-{year}.xlsx");
            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

            await File.WriteAllBytesAsync(filePath, fileBytes, cancellationToken);

            _logger.LogInformation("Downloaded XLSX: {Path}", filePath);

            return filePath;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error scraping Southwark for {Month} {Year}", month, year);
            throw;
        }
    }

    private async Task<string?> FindDownloadLink(string month, int year, CancellationToken cancellationToken)
    {
        using var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");

        var response = await client.GetAsync(BaseUrl, cancellationToken);
        response.EnsureSuccessStatusCode();

        var html = await response.Content.ReadAsStringAsync(cancellationToken);
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        var monthText = char.ToUpper(month[0]) + month.Substring(1).ToLower();
        var searchText = $"{monthText} {year}";

        _logger.LogInformation("Searching for: {SearchText}", searchText);

        var links = doc.DocumentNode.SelectNodes("//a[@href]");
        if (links == null) return null;

        foreach (var link in links)
        {
            var href = link.GetAttributeValue("href", "");
            var text = link.InnerText.Trim();

            if ((text.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                href.Contains($"spending_{month}_{year}", StringComparison.OrdinalIgnoreCase)) &&
                href.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
            {
                var fullUrl = href.StartsWith("http")
                    ? href
                    : $"https://www.southwark.gov.uk{href}";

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