using HtmlAgilityPack;
using Microsoft.Extensions.Logging;
using CouncilSpending.Application.Interfaces;

namespace CouncilSpending.Infrastructure.Services.Scrapers.London;

public class BromleyScraperService : ICouncilScraperService
{
    private readonly ILogger<BromleyScraperService> _logger;
    private readonly HttpClient _httpClient;
    private const string BaseUrl = "https://www.bromley.gov.uk/council-democracy/council-spending/2";

    public BromleyScraperService(
        ILogger<BromleyScraperService> logger,
        IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _httpClient = httpClientFactory.CreateClient();
    }

    public bool CanHandle(string councilSlug)
    {
        return councilSlug.Equals("bromley", StringComparison.OrdinalIgnoreCase);
    }

    public async Task<string> ScrapeAsync(
        string month,
        int year,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Scraping Bromley for {Month} {Year}", month, year);

         
            var listingHtml = await DownloadPageAsync(BaseUrl, cancellationToken);
            var intermediatePageUrl = FindIntermediatePageLink(listingHtml, month, year);

            if (intermediatePageUrl == null)
            {
                throw new InvalidOperationException($"Could not find intermediate page link for {month} {year}");
            }

            _logger.LogInformation("Found intermediate page: {Url}", intermediatePageUrl);

          
            var intermediateHtml = await DownloadPageAsync(intermediatePageUrl, cancellationToken);
            var downloadUrl = FindDownloadLink(intermediateHtml);

            if (downloadUrl == null)
            {
                throw new InvalidOperationException($"Could not find download link for {month} {year}");
            }

            _logger.LogInformation("Found download URL: {Url}", downloadUrl);

         
            var fileBytes = await DownloadFileAsync(downloadUrl, cancellationToken);
            var tempPath = Path.Combine(Path.GetTempPath(), "council-spending", $"bromley-{month}-{year}.xlsx");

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
            _logger.LogError(ex, "Error scraping Bromley for {Month} {Year}", month, year);
            throw;
        }
    }

    private async Task<string> DownloadPageAsync(string url, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Downloading page: {Url}", url);

        var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");

        var response = await _httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var html = await response.Content.ReadAsStringAsync(cancellationToken);
        _logger.LogInformation("Page downloaded successfully, length: {Length}", html.Length);

        return html;
    }

    private string? FindIntermediatePageLink(string html, string month, int year)
    {
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        var searchText = $"{char.ToUpper(month[0])}{month[1..]} {year}";
        _logger.LogInformation("Searching for intermediate page link containing: {SearchText}", searchText);

        var links = doc.DocumentNode.SelectNodes("//a[@href]");
        if (links == null)
        {
            _logger.LogWarning("No links found on main page");
            return null;
        }

        foreach (var link in links)
        {
            var linkText = link.InnerText.Trim();
            var href = link.GetAttributeValue("href", "");

            if (linkText.Contains(searchText, StringComparison.OrdinalIgnoreCase))
            {
                var fullUrl = href.StartsWith("http") ? href : $"https://www.bromley.gov.uk{href}";
                _logger.LogInformation("Found intermediate page link: {Url}", fullUrl);
                return fullUrl;
            }
        }

        _logger.LogWarning("No matching intermediate page link found for {SearchText}", searchText);
        return null;
    }

    private string? FindDownloadLink(string html)
    {
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        _logger.LogInformation("Searching for Excel download link");

       
        var links = doc.DocumentNode.SelectNodes("//a[contains(@class, 'download__link')]");
        if (links == null)
        {
            _logger.LogWarning("No download links found");
            return null;
        }

        foreach (var link in links)
        {
            var href = link.GetAttributeValue("href", "");
            
           
            var linkHtml = link.InnerHtml;
            if (linkHtml.Contains("XLSX", StringComparison.OrdinalIgnoreCase) && 
                !string.IsNullOrEmpty(href))
            {
                var fullUrl = href.StartsWith("http") ? href : $"https://www.bromley.gov.uk{href}";
                _logger.LogInformation("Found Excel download link: {Url}", fullUrl);
                return fullUrl;
            }
        }

        _logger.LogWarning("No Excel download link found");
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