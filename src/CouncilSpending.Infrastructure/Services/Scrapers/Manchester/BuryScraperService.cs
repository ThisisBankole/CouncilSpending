using HtmlAgilityPack;
using Microsoft.Extensions.Logging;
using CouncilSpending.Application.Interfaces;

namespace CouncilSpending.Infrastructure.Services.Scrapers.Manchester;

public class BuryScraperService : ICouncilScraperService
{
    private readonly ILogger<BuryScraperService> _logger;
    private readonly HttpClient _httpClient;
    private const string BaseUrl = "https://www.bury.gov.uk/council-and-democracy/budgets-and-spending/payments-to-suppliers";

    public BuryScraperService(
        ILogger<BuryScraperService> logger,
        IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _httpClient = httpClientFactory.CreateClient();
    }

    public bool CanHandle(string councilSlug)
    {
        return councilSlug.Equals("bury", StringComparison.OrdinalIgnoreCase);
    }

    public async Task<string> ScrapeAsync(
        string month,
        int year,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation(
                "Starting Bury scrape for {Month} {Year}",
                month,
                year);

            // Download the webpage
            var html = await DownloadPageAsync(cancellationToken);

            // Find the XLSX download link (Bury uses Excel files)
            var downloadUrl = FindDownloadLink(html, month, year);

            if (string.IsNullOrEmpty(downloadUrl))
            {
                throw new InvalidOperationException(
                    $"Could not find download link for {month} {year}");
            }

            _logger.LogInformation("Found download URL: {Url}", downloadUrl);

            // Download the file
            var localFilePath = await DownloadFileAsync(
                downloadUrl,
                month,
                year,
                cancellationToken);

            _logger.LogInformation(
                "Successfully downloaded file to: {Path}",
                localFilePath);

            return localFilePath;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error scraping Bury for {Month} {Year}",
                month,
                year);
            throw;
        }
    }

    private async Task<string> DownloadPageAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Downloading page: {Url}", BaseUrl);

        var request = new HttpRequestMessage(HttpMethod.Get, BaseUrl);
        request.Headers.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");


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

        // Bury typically has links like "Payments to Suppliers April 2025.xlsx"
        var searchText = $"{char.ToUpper(month[0])}{month.Substring(1)} {year}";
        
        _logger.LogInformation("Searching for link containing: {SearchText}", searchText);

        // Find all anchor tags
        var links = doc.DocumentNode.SelectNodes("//a[@href]");

        if (links == null)
        {
            _logger.LogWarning("No links found on page");
            return null;
        }

        foreach (var link in links)
        {
            var href = link.GetAttributeValue("href", string.Empty);
            var text = link.InnerText.Trim();

            _logger.LogDebug("Checking link: Text={Text}, Href={Href}", text, href);

            // Look for Excel files (.xlsx or .xls) containing the month and year
            if ((href.Contains(".xlsx", StringComparison.OrdinalIgnoreCase) || 
                 href.Contains(".xls", StringComparison.OrdinalIgnoreCase)) &&
                (text.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                 href.Contains(month, StringComparison.OrdinalIgnoreCase)))
            {
                // Make sure it's an absolute URL
                if (!href.StartsWith("http"))
                {
                    // Bury uses relative URLs
                    href = $"https://www.bury.gov.uk{href}";
                }

                _logger.LogInformation("Found matching link: {Href}", href);
                return href;
            }
        }

        _logger.LogWarning("No matching download link found for {Month} {Year}", month, year);
        return null;
    }

    private async Task<string> DownloadFileAsync(
        string url,
        string month,
        int year,
        CancellationToken cancellationToken)
    {
        // Create temp directory
        var tempDir = Path.Combine(Path.GetTempPath(), "council-spending");
        Directory.CreateDirectory(tempDir);

        // Create filename
        var filename = $"bury-{month}-{year}.xlsx";
        var localPath = Path.Combine(tempDir, filename);

        _logger.LogInformation("Downloading file from {Url} to {Path}", url, localPath);

        var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");
        

        // Download the file
        var response = await _httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        await using var fileStream = File.Create(localPath);
        await response.Content.CopyToAsync(fileStream, cancellationToken);

        _logger.LogInformation("File downloaded successfully: {Path}, Size: {Size} bytes",
            localPath, new FileInfo(localPath).Length);

        return localPath;
    }
}