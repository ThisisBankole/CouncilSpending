using HtmlAgilityPack;
using CouncilSpending.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace CouncilSpending.Infrastructure.Services.Scrapers.Manchester;

public class StockportScraperService : ICouncilScraperService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<StockportScraperService> _logger;
    private const string BaseUrl = "https://www.data.gov.uk";
    private const string DatasetUrl = "https://www.data.gov.uk/dataset/0c5487f4-c863-4f99-b882-459d3acf4b54/stockport-council-all-spend";

    public StockportScraperService(
        ILogger<StockportScraperService> logger,
        IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _httpClient = httpClientFactory.CreateClient();
        _httpClient.DefaultRequestHeaders.Add("User-Agent", 
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");
    }

    public bool CanHandle(string councilSlug)
    {
        return councilSlug.Equals("stockport", StringComparison.OrdinalIgnoreCase);
    }

    public async Task<string> ScrapeAsync(
        string month,
        int year,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Scraping Stockport for {Month} {Year}", month, year);

            var downloadUrl = await FindMonthlyFileAsync(month, year, cancellationToken);

            if (downloadUrl == null)
            {
                throw new InvalidOperationException($"Could not find CSV file for {month} {year}");
            }

            _logger.LogInformation("Found download URL: {Url}", downloadUrl);

            var localFilePath = await DownloadFileAsync(downloadUrl, month, year, cancellationToken);

            return localFilePath;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error scraping Stockport for {Month} {Year}", month, year);
            throw;
        }
    }

    private async Task<string?> FindMonthlyFileAsync(
        string month,
        int year,
        CancellationToken cancellationToken)
    {
        var response = await _httpClient.GetAsync(DatasetUrl, cancellationToken);
        response.EnsureSuccessStatusCode();

        var html = await response.Content.ReadAsStringAsync(cancellationToken);
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        var links = doc.DocumentNode.SelectNodes("//a[@href]");
        if (links == null) return null;

        var monthCapitalized = char.ToUpper(month[0]) + month.Substring(1).ToLower();

        _logger.LogInformation("Looking for: 'All Spend {Month} {Year}'", monthCapitalized, year);

        foreach (var link in links)
        {
            var href = link.GetAttributeValue("href", "");
            var text = link.InnerText.Trim();

            if (!href.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
                continue;

            var textLower = text.ToLower();
            var hrefLower = href.ToLower();

            bool hasMonth = textLower.Contains(month.ToLower()) || hrefLower.Contains(month.ToLower());
            bool hasYear = textLower.Contains(year.ToString()) || hrefLower.Contains(year.ToString());
            bool hasSpend = textLower.Contains("spend") || hrefLower.Contains("spend");

            if (hasMonth && hasYear && hasSpend)
            {
                _logger.LogInformation("Found matching file: {Text} -> {Href}", text, href);
                
                if (href.StartsWith("http"))
                {
                    return href;
                }
                else if (href.StartsWith("/"))
                {
                    return $"{BaseUrl}{href}";
                }
                else
                {
                    return href;
                }
            }
        }

        _logger.LogWarning("No CSV file found for {Month} {Year}", month, year);
        return null;
    }

    private async Task<string> DownloadFileAsync(
        string url,
        string month,
        int year,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Downloading file from: {Url}", url);

        var response = await _httpClient.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();

        var tempPath = Path.GetTempPath();
        var fileName = $"stockport-{month.ToLower()}-{year}.csv";
        var fullPath = Path.Combine(tempPath, fileName);

        using (var fileStream = File.Create(fullPath))
        {
            await response.Content.CopyToAsync(fileStream, cancellationToken);
        }

        _logger.LogInformation("File downloaded successfully: {Path}", fullPath);

        return fullPath;
    }
}