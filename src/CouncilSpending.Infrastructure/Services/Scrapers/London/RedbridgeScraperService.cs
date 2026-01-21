using Microsoft.Extensions.Logging;
using CouncilSpending.Application.Interfaces;
using HtmlAgilityPack;

namespace CouncilSpending.Infrastructure.Services.Scrapers.London;

public class RedbridgeScraperService : ICouncilScraperService
{
    private readonly ILogger<RedbridgeScraperService> _logger;
    private readonly IHttpClientFactory _httpClientFactory;
    private const string BaseUrl = "https://data.redbridge.gov.uk/Download/finance/payments-over-500-2025-26";

    public RedbridgeScraperService(
        ILogger<RedbridgeScraperService> logger,
        IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _httpClientFactory = httpClientFactory;
    }

    public bool CanHandle(string councilSlug)
    {
        return councilSlug.Equals("redbridge", StringComparison.OrdinalIgnoreCase);
    }

    public async Task<string> ScrapeAsync(
        string month,
        int year,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Scraping Redbridge for {Month} {Year}", month, year);

            var downloadUrl = await FindMonthlyDownloadLink(month, year, cancellationToken);

            if (downloadUrl == null)
                throw new InvalidOperationException($"Could not find file for {month} {year}");

            _logger.LogInformation("Found download URL: {Url}", downloadUrl);

            var fileBytes = await DownloadFileAsync(downloadUrl, cancellationToken);

            var filePath = Path.Combine(Path.GetTempPath(), "council-spending", $"redbridge-{month}-{year}.csv");
            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

            await File.WriteAllBytesAsync(filePath, fileBytes, cancellationToken);

            var content = await File.ReadAllTextAsync(filePath, System.Text.Encoding.UTF8, cancellationToken);

            var fixedContent = System.Text.RegularExpressions.Regex.Replace(
            content,
            @",(\d{2}/\d{2}/\d{4} \d{2}:\d{2}:\d{2}),",
            @",""$1"","
        );

            fixedContent = fixedContent.Replace("\"O\"", "\"\"O\"\"");

            fixedContent = System.Text.RegularExpressions.Regex.Replace(
                fixedContent,
                @"(\d{2}/\d{2}/\d{4}) \d{2}:\d{2}:\d{2}",
                "$1"
            );

            await File.WriteAllTextAsync(filePath, fixedContent, System.Text.Encoding.UTF8, cancellationToken);

            _logger.LogInformation("Downloaded CSV: {Path}", filePath);

            return filePath;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error scraping Redbridge for {Month} {Year}", month, year);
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

        var monthText = char.ToUpper(month[0]) + month.Substring(1).ToLower(); // "April"

        _logger.LogInformation("Searching for: {Month} {Year}", monthText, year);

        var links = doc.DocumentNode.SelectNodes("//a[@href]");
        if (links == null) return null;

        foreach (var link in links)
        {
            var href = link.GetAttributeValue("href", "");
            var text = link.InnerText;

            // Match: "Download April 2025 as CSV"
            if (text.Contains($"Download {monthText} {year} as CSV", StringComparison.OrdinalIgnoreCase) ||
                (href.Contains($"{month}-{year}", StringComparison.OrdinalIgnoreCase) && href.Contains("CSV")))
            {
                var fullUrl = href.StartsWith("http")
                    ? href
                    : $"https://data.redbridge.gov.uk{href}";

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