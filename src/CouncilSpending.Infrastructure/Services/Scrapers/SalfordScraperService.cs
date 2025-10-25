using HtmlAgilityPack;
using Microsoft.Extensions.Logging;
using CouncilSpending.Application.Interfaces;

namespace CouncilSpending.Infrastructure.Services.Scrapers;

public class SalfordScraperService : ICouncilScraperService
{
    private readonly ILogger<SalfordScraperService> _logger;
    private readonly HttpClient _httpClient;
    private const string BaseUrl = "https://www.salford.gov.uk/your-council/finance/council-expenditure-over-500/";

    public SalfordScraperService(
        ILogger<SalfordScraperService> logger,
        IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _httpClient = httpClientFactory.CreateClient();
    }

    public bool CanHandle(string councilSlug)
    {
        return councilSlug.Equals("salford", StringComparison.OrdinalIgnoreCase);
    }

    public async Task<string> ScrapeAsync(
        string month, 
        int year, 
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation(
                "Starting Salford scrape for {Month} {Year}", 
                month, 
                year);

            //  Download the webpage
            var html = await DownloadPageAsync(cancellationToken);

            // Find the CSV download link
            var downloadUrl = FindDownloadLink(html, month, year);

            if (string.IsNullOrEmpty(downloadUrl))
            {
                throw new InvalidOperationException(
                    $"Could not find download link for {month} {year}");
            }

            _logger.LogInformation("Found download URL: {Url}", downloadUrl);

            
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
                "Error scraping Salford for {Month} {Year}", 
                month, 
                year);
            throw;
        }
    }

    private async Task<string> DownloadPageAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Downloading page: {Url}", BaseUrl);

        var response = await _httpClient.GetAsync(BaseUrl, cancellationToken);
        response.EnsureSuccessStatusCode();

        var html = await response.Content.ReadAsStringAsync(cancellationToken);
        
        _logger.LogInformation("Page downloaded successfully, length: {Length}", html.Length);
        
        return html;
    }

    private string? FindDownloadLink(string html, string month, int year)
    {
        _logger.LogInformation("Parsing HTML to find download link for {Month} {Year}", month, year);

        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        // Find all links
        var links = doc.DocumentNode.SelectNodes("//a[@href]");

        if (links == null)
        {
            _logger.LogWarning("No links found in HTML");
            return null;
        }

        _logger.LogInformation("Found {Count} links in page", links.Count);

        var monthLower = month.ToLowerInvariant();

        foreach (var link in links)
        {
            var href = link.GetAttributeValue("href", string.Empty);
            var text = link.InnerText.Trim();

            // CRITICAL: Only accept CSV files!
            var hrefLower = href.ToLowerInvariant();
            
            if (!hrefLower.EndsWith(".csv"))
            {
                continue; // Skip non-CSV files
            }

            // Check if href contains the month and year
            if (hrefLower.Contains(monthLower) && hrefLower.Contains(year.ToString()))
            {
                _logger.LogInformation("Match found in href: {Href}", href);
                
                // Make absolute URL if needed
                if (href.StartsWith("http"))
                {
                    return href;
                }
                else
                {
                    return $"https://www.salford.gov.uk{href}";
                }
            }

            // Also check link text but ONLY for CSV links
            var textLower = text.ToLowerInvariant();
            
            if (textLower.Contains(monthLower) && 
                textLower.Contains(year.ToString()) &&
                (textLower.Contains("expenditure") || textLower.Contains("report") || textLower.Contains("csv")))
            {
                _logger.LogInformation("Match found in text: {Text}, href: {Href}", text, href);
                
                // Make absolute URL if needed
                if (href.StartsWith("http"))
                {
                    return href;
                }
                else
                {
                    return $"https://www.salford.gov.uk{href}";
                }
            }
        }

        _logger.LogWarning("No matching CSV link found for {Month} {Year}", month, year);
        return null;
    }

    private async Task<string> DownloadFileAsync(
        string url, 
        string month, 
        int year, 
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Downloading file from: {Url}", url);

        // Download file
        var response = await _httpClient.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();

        // Check content type
        var contentType = response.Content.Headers.ContentType?.MediaType;
        _logger.LogInformation("Content-Type: {ContentType}", contentType);

        if (contentType != null && contentType.Contains("pdf"))
        {
            throw new InvalidOperationException(
                $"Downloaded file is a PDF, not CSV. URL: {url}");
        }

        var fileBytes = await response.Content.ReadAsByteArrayAsync(cancellationToken);
        
        _logger.LogInformation("Downloaded {Size} bytes", fileBytes.Length);

        // Save to temp location
        var fileName = $"salford-{month}-{year}.csv";
        var tempPath = Path.Combine(Path.GetTempPath(), "council-spending", fileName);
        
        // Create directory if needed
        var directory = Path.GetDirectoryName(tempPath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        // Write file
        await File.WriteAllBytesAsync(tempPath, fileBytes, cancellationToken);
        
        _logger.LogInformation("Saved file to: {Path}", tempPath);

        return tempPath;
    }
}