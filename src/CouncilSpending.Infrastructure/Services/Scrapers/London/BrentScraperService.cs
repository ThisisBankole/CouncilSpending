using HtmlAgilityPack;
using Microsoft.Extensions.Logging;
using CouncilSpending.Application.Interfaces;

namespace CouncilSpending.Infrastructure.Services.Scrapers.London;

public class BrentScraperService : ICouncilScraperService
{
    private readonly ILogger<BrentScraperService> _logger;
    private readonly IHttpClientFactory _httpClientFactory;
    private const string BaseUrl = "https://data.brent.gov.uk/dataset/what-we-spend-vq756";

    public BrentScraperService(
        ILogger<BrentScraperService> logger,
        IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _httpClientFactory = httpClientFactory;
    }

    public bool CanHandle(string councilSlug)
    {
        return councilSlug.Equals("brent", StringComparison.OrdinalIgnoreCase);
    }

    public async Task<string> ScrapeAsync(
        string month,
        int year,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Scraping Brent for {Month} {Year}", month, year);

            var quarter = GetQuarterFromMonth(month);
            
            // Download page and find the correct link
            var downloadUrl = await FindDownloadLink(quarter, year, cancellationToken);

            if (downloadUrl == null)
            {
                throw new InvalidOperationException($"Could not find download link for {quarter} {year}");
            }

            _logger.LogInformation("Found download URL: {Url}", downloadUrl);

            var fileBytes = await DownloadFileAsync(downloadUrl, cancellationToken);
           
            // Remove title row
            var lines = System.Text.Encoding.UTF8.GetString(fileBytes).Split('\n');
            var cleanedContent = string.Join('\n', lines.Skip(1));
            var cleanedBytes = System.Text.Encoding.UTF8.GetBytes(cleanedContent);
            
            var tempPath = Path.Combine(Path.GetTempPath(), "council-spending", $"brent-{quarter.ToLower()}-{year}.csv");

            var directory = Path.GetDirectoryName(tempPath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            await File.WriteAllBytesAsync(tempPath, cleanedBytes, cancellationToken);

            _logger.LogInformation("Downloaded to: {Path}", tempPath);

            return tempPath;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error scraping Brent for {Month} {Year}", month, year);
            throw;
        }
    }

    private async Task<string?> FindDownloadLink(string quarter, int year, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Downloading page: {Url}", BaseUrl);
        
        using var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");
        
        var response = await client.GetAsync(BaseUrl, cancellationToken);
        response.EnsureSuccessStatusCode();
        
        var html = await response.Content.ReadAsStringAsync(cancellationToken);
        
        var doc = new HtmlDocument();
        doc.LoadHtml(html);
        
        var quarterVariations = GetQuarterTextVariations(quarter, year);
        
        _logger.LogInformation("Searching for CSV link with quarter variations: {Variations}", 
            string.Join(", ", quarterVariations));
        
        var links = doc.DocumentNode.SelectNodes("//a[@href]");
        if (links == null)
        {
            _logger.LogWarning("No links found on page");
            return null;
        }
        
        foreach (var link in links)
        {
            var href = link.GetAttributeValue("href", "");
            var text = link.InnerText.Trim();
            
            // Must be a CSV link
            if (!href.EndsWith(".csv", StringComparison.OrdinalIgnoreCase)) 
                continue;
            
            // Check if link text contains any quarter variation
            foreach (var variation in quarterVariations)
            {
                if (text.Contains(variation, StringComparison.OrdinalIgnoreCase))
                {
                    _logger.LogInformation("Found matching link: '{Text}' -> {Href}", text, href);
                    var fullUrl = href.StartsWith("http") ? href : $"https://data.brent.gov.uk{href}";
                    return fullUrl;
                }
            }
        }
        
        _logger.LogWarning("No matching CSV link found for {Quarter} {Year}", quarter, year);
        return null;
    }

    private string[] GetQuarterTextVariations(string quarter, int year)
    {
        return quarter switch
        {
            "Q1" => new[] { $"Apr {year}", $"Jun {year}" },
            "Q2" => new[] { $"Jul {year}", $"Sept {year}", $"Sep {year}" },
            "Q3" => new[] { $"Oct {year}", $"Dec {year}" },
            "Q4" => new[] { $"Jan {year}", $"Mar {year}" },
            _ => Array.Empty<string>()
        };
    }

    private string GetQuarterFromMonth(string month)
    {
        return month.ToLower() switch
        {
            "january" or "february" or "march" => "Q4",
            "april" or "may" or "june" => "Q1",
            "july" or "august" or "september" => "Q2",
            "october" or "november" or "december" => "Q3",
            _ => throw new ArgumentException($"Invalid month: {month}")
        };
    }

    private async Task<byte[]> DownloadFileAsync(string url, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Downloading file: {Url}", url);

        using var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");
        client.DefaultRequestHeaders.Add("Accept", "text/csv,application/csv,*/*");
        client.DefaultRequestHeaders.Add("Referer", BaseUrl);

        var response = await client.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();

        var fileBytes = await response.Content.ReadAsByteArrayAsync(cancellationToken);
        _logger.LogInformation("File downloaded, size: {Size} bytes", fileBytes.Length);

        return fileBytes;
    }
}