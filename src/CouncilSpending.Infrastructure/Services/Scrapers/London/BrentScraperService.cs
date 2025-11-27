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
            
            
            var downloadUrl = await TryDownloadUrls(quarter, year, cancellationToken);

            if (downloadUrl == null)
            {
                throw new InvalidOperationException($"Could not download CSV file for {month} {year}");
            }

            _logger.LogInformation("Successfully downloaded from: {Url}", downloadUrl);

            var fileBytes = await DownloadFileAsync(downloadUrl, cancellationToken);
           
            var lines = System.Text.Encoding.UTF8.GetString(fileBytes).Split('\n');
            var cleanedContent = string.Join('\n', lines.Skip(1));
            var cleanedBytes = System.Text.Encoding.UTF8.GetBytes(cleanedContent);
            
            var tempPath = Path.Combine(Path.GetTempPath(), "council-spending", $"brent-{month}-{year}.csv");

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

    private async Task<string?> TryDownloadUrls(string quarter, int year, CancellationToken cancellationToken)
    {
        var urls = BuildDirectDownloadUrls(quarter, year);

        foreach (var url in urls)
        {
            try
            {
                _logger.LogInformation("Trying URL: {Url}", url);
                
                var handler = new HttpClientHandler
                {
                    AutomaticDecompression = System.Net.DecompressionMethods.All
                };

                using var client = new HttpClient(handler);
                client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36");
                
                var response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
                
                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Found working URL: {Url}", url);
                    return url;
                }
                
                _logger.LogWarning("URL returned {StatusCode}: {Url}", response.StatusCode, url);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to access URL: {Url}", url);
            }
        }

        return null;
    }

    private string[] BuildDirectDownloadUrls(string quarter, int year)
    {
        var quarterTexts = quarter switch
        {
            "Q1" => new[] { $"Apr {year} - Jun {year}" },
            "Q2" => new[] { $"Jul {year}-Sept {year}", $"Jul {year}-Sep {year}" },
            "Q3" => new[] { $"Oct {year} - Dec {year}" },
            "Q4" => new[] { $"Jan {year} - Mar {year}" },
            _ => throw new ArgumentException($"Invalid quarter: {quarter}")
        };

        return quarterTexts
            .Select(qt => {
                var encodedText = System.Web.HttpUtility.UrlEncode($"Transparency Report {qt}.csv");
                return $"https://data.brent.gov.uk/download/vq756/wgh/{encodedText}";
            })
            .ToArray();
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

        var handler = new HttpClientHandler
        {
            AutomaticDecompression = System.Net.DecompressionMethods.All
        };

        using var client = new HttpClient(handler);
        client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36");
        client.DefaultRequestHeaders.Add("Accept", "text/csv,application/csv,*/*");
        client.DefaultRequestHeaders.Add("Referer", BaseUrl);

        var response = await client.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();

        var fileBytes = await response.Content.ReadAsByteArrayAsync(cancellationToken);
        _logger.LogInformation("File downloaded, size: {Size} bytes", fileBytes.Length);

        return fileBytes;
    }
}