using HtmlAgilityPack;
using Microsoft.Extensions.Logging;
using CouncilSpending.Application.Interfaces;

namespace CouncilSpending.Infrastructure.Services.Scrapers.London;

public class BarnetScraperService : ICouncilScraperService
{
    private readonly ILogger<BarnetScraperService> _logger;
    private readonly HttpClient _httpClient;
    private const string BaseUrl = "https://open.barnet.gov.uk/dataset/expenditure-reporting-202526-e6p4n";

    public BarnetScraperService(
        ILogger<BarnetScraperService> logger,
        IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _httpClient = httpClientFactory.CreateClient();
    }

    public bool CanHandle(string councilSlug)
    {
        return councilSlug.Equals("barnet", StringComparison.OrdinalIgnoreCase);
    }

    public async Task<string> ScrapeAsync(
        string month,
        int year,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Scraping Barnet for {Month} {Year}", month, year);

            var html = await DownloadPageAsync(cancellationToken);
            var downloadUrl = FindDownloadLink(html, month, year);

            if (downloadUrl == null)
            {
                throw new InvalidOperationException($"Could not find CSV file for {month} {year}");
            }

            _logger.LogInformation("Found download URL: {Url}", downloadUrl);

            var fileBytes = await DownloadFileAsync(downloadUrl, cancellationToken);
            var tempPath = Path.Combine(Path.GetTempPath(), "council-spending", $"barnet-{month}-{year}.csv");

            var directory = Path.GetDirectoryName(tempPath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            await File.WriteAllBytesAsync(tempPath, fileBytes, cancellationToken);

            _logger.LogInformation("Downloaded to: {Path}", tempPath);

            return tempPath;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error scraping Barnet for {Month} {Year}", month, year);
            throw;
        }
    }

    private async Task<string> DownloadPageAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Downloading page: {Url}", BaseUrl);

        var request = new HttpRequestMessage(HttpMethod.Get, BaseUrl);
        request.Headers.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");

        var response = await _httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var html = await response.Content.ReadAsStringAsync(cancellationToken);
        _logger.LogInformation("Page downloaded successfully, length: {Length}", html.Length);

        return html;
    }

    private string? FindDownloadLink(string html, string month, int year)
    {
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        var searchText = $"{char.ToUpper(month[0])}{month[1..]} {year}";
        _logger.LogInformation("Searching for link containing: {SearchText}", searchText);

        var links = doc.DocumentNode.SelectNodes("//a[@href]");
        if (links == null)
        {
            _logger.LogWarning("No links found on page");
            return null;
        }

        foreach (var link in links)
        {
            var linkText = link.InnerText.Trim();
            var href = link.GetAttributeValue("href", "");

            if (linkText.Contains(searchText, StringComparison.OrdinalIgnoreCase) && 
                href.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            {
                return href.StartsWith("http") ? href : $"https://open.barnet.gov.uk{href}";
            }
        }

        _logger.LogWarning("No matching CSV link found for {SearchText}", searchText);
        return null;
    }

    private async Task<byte[]> DownloadFileAsync(string url, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Downloading file: {Url}", url);

        var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");

        var response = await _httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var fileBytes = await response.Content.ReadAsByteArrayAsync(cancellationToken);
        _logger.LogInformation("File downloaded, size: {Size} bytes", fileBytes.Length);

        return fileBytes;
    }
}