using HtmlAgilityPack;
using Microsoft.Extensions.Logging;
using CouncilSpending.Application.Interfaces;

namespace CouncilSpending.Infrastructure.Services.Scrapers.London;

public class BexleyScraperService : ICouncilScraperService
{
    private readonly ILogger<BexleyScraperService> _logger;
    private readonly HttpClient _httpClient;
    private const string BaseUrl = "https://www.bexley.gov.uk/bexley-business-employment/business-services/contracts-tenders-and-procurement/expenditure-records/publication-payments-over-ps500";

    public BexleyScraperService(
        ILogger<BexleyScraperService> logger,
        IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _httpClient = httpClientFactory.CreateClient();
    }

    public bool CanHandle(string councilSlug)
    {
        return councilSlug.Equals("bexley", StringComparison.OrdinalIgnoreCase);
    }

    public async Task<string> ScrapeAsync(
        string month,
        int year,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Scraping Bexley for {Month} {Year}", month, year);

            var html = await DownloadPageAsync(cancellationToken);
            var downloadUrl = FindDownloadLink(html, month, year);

            if (downloadUrl == null)
            {
                throw new InvalidOperationException($"Could not find CSV file for {month} {year}");
            }

            _logger.LogInformation("Found download URL: {Url}", downloadUrl);

            var fileBytes = await DownloadFileAsync(downloadUrl, cancellationToken);

            var lines = System.Text.Encoding.UTF8.GetString(fileBytes).Split('\n');

            string tempPath;
            var firstLine = lines[0];
            if (!firstLine.Contains("Payment Date", StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogInformation("Title row detected, removing it");
                var cleanedContent = string.Join('\n', lines.Skip(1));
                var cleanedBytes = System.Text.Encoding.UTF8.GetBytes(cleanedContent);


                tempPath = Path.Combine(Path.GetTempPath(), "council-spending", $"bexley-{month}-{year}.csv");

                var directory = Path.GetDirectoryName(tempPath);

                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);

                }

                await File.WriteAllBytesAsync(tempPath, cleanedBytes, cancellationToken); 

            }
            else
            {
                _logger.LogInformation("No title row, using file as-is");
                
                tempPath = Path.Combine(Path.GetTempPath(), "council-spending", $"bexley-{month}-{year}.csv");
                var directory = Path.GetDirectoryName(tempPath);
                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                await File.WriteAllBytesAsync(tempPath, fileBytes, cancellationToken);
            }

            _logger.LogInformation("Downloaded to: {Path}", tempPath);

            return tempPath;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error scraping Bexley for {Month} {Year}", month, year);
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
                (href.EndsWith(".csv", StringComparison.OrdinalIgnoreCase) || 
                 linkText.Contains("CSV", StringComparison.OrdinalIgnoreCase)))
            {
                var fullUrl = href.StartsWith("http") ? href : $"https://www.bexley.gov.uk{href}";
                return fullUrl;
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