using Microsoft.Extensions.Logging;
using CouncilSpending.Application.Interfaces;
using HtmlAgilityPack;

namespace CouncilSpending.Infrastructure.Services.Scrapers.London;

public class LewishamScraperService : ICouncilScraperService
{
    private readonly ILogger<LewishamScraperService> _logger;
    private readonly IHttpClientFactory _httpClientFactory;
    private const string BaseUrl = "https://lewisham.gov.uk/mayorandcouncil/aboutthecouncil/finances/council-spending-over-250";

    public LewishamScraperService(
        ILogger<LewishamScraperService> logger,
        IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _httpClientFactory = httpClientFactory;
    }

    public bool CanHandle(string councilSlug)
    {
        return councilSlug.Equals("lewisham", StringComparison.OrdinalIgnoreCase);
    }

    public async Task<string> ScrapeAsync(
        string month,
        int year,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Scraping Lewisham for {Month} {Year}", month, year);

            var downloadUrl = await FindMonthlyDownloadLink(month, year, cancellationToken);

            if (downloadUrl == null)
                throw new InvalidOperationException($"Could not find file for {month} {year}");

            _logger.LogInformation("Found download URL: {Url}", downloadUrl);

            var fileBytes = await DownloadFileAsync(downloadUrl, cancellationToken);

            var filePath = Path.Combine(Path.GetTempPath(), "council-spending", $"lewisham-{month}-{year}.csv");
            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

            // Remove title row (first line before headers) at the byte level:
            // the file is Windows-1252, so a UTF-8 decode/re-encode round-trip
            // destroys the £ in the amount header
            _logger.LogInformation("Removing title row from Lewisham CSV");
            var firstNewline = Array.IndexOf(fileBytes, (byte)'\n');
            var cleanedBytes = firstNewline >= 0
                ? fileBytes[(firstNewline + 1)..]
                : fileBytes;

            await File.WriteAllBytesAsync(filePath, cleanedBytes, cancellationToken);

            _logger.LogInformation("Downloaded to: {Path}", filePath);

            return filePath;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error scraping Lewisham for {Month} {Year}", month, year);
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

        // Format: "April 2025 payments over £250"
        var monthText = char.ToUpper(month[0]) + month.Substring(1).ToLower();
        var searchText = $"{monthText} {year}";
        
        _logger.LogInformation("Searching for: {SearchText}", searchText);

        var links = doc.DocumentNode.SelectNodes("//a[@href]");
        if (links == null) return null;

        foreach (var link in links)
        {
            var href = link.GetAttributeValue("href", "");
            var text = link.InnerText.Trim();

            if (text.Contains(searchText, StringComparison.OrdinalIgnoreCase) &&
                href.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            {
                var fullUrl = href.StartsWith("http") 
                    ? href 
                    : $"https://lewisham.gov.uk{href}";
                
                _logger.LogInformation("Found link: {Text} -> {Url}", text, fullUrl);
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