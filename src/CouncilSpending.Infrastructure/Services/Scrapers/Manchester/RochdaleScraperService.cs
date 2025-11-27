using HtmlAgilityPack;
using CouncilSpending.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace CouncilSpending.Infrastructure.Services.Scrapers.Manchester;

public class RochdaleScraperService : ICouncilScraperService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<RochdaleScraperService> _logger;
    private const string BaseUrl = "https://www.data.gov.uk";
    private const string DatasetUrl = "https://www.data.gov.uk/dataset/b7e5bb16-dc43-44d3-979d-529fd7f5af13/council-spending-over-500";

    public RochdaleScraperService(
        ILogger<RochdaleScraperService> logger,
        IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _httpClient = httpClientFactory.CreateClient();
        _httpClient.DefaultRequestHeaders.Add("User-Agent", 
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");
    }

    public bool CanHandle(string councilSlug)
    {
        return councilSlug.Equals("rochdale", StringComparison.OrdinalIgnoreCase);
    }

    public async Task<string> ScrapeAsync(
        string month,
        int year,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Scraping Rochdale for {Month} {Year}", month, year);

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
            _logger.LogError(ex, "Error scraping Rochdale for {Month} {Year}", month, year);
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

        var monthVariations = GetMonthVariations(month);

        _logger.LogInformation("Looking for month variations: {Variations}", 
            string.Join(", ", monthVariations));

        foreach (var link in links)
        {
            var href = link.GetAttributeValue("href", "");
            var text = link.InnerText.ToLower();

         
            if (!href.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
                continue;

       
            if (!href.Contains(year.ToString()))
                continue;

           
            var hrefLower = href.ToLower();
            bool hasMonth = monthVariations.Any(m => hrefLower.Contains(m.ToLower()));

            if (hasMonth)
            {
                _logger.LogInformation("Found matching file: {Href}", href);
                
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

    private List<string> GetMonthVariations(string month)
    {
        var monthLower = month.ToLowerInvariant();
        
        var variations = new List<string>();
        
    
        switch (monthLower)
        {
            case "january":
                variations.AddRange(new[] { "january", "jan", "JAN", "JANUARY" });
                break;
            case "february":
                variations.AddRange(new[] { "february", "feb", "FEB", "FEBRUARY" });
                break;
            case "march":
                variations.AddRange(new[] { "march", "mar", "MAR", "MARCH" });
                break;
            case "april":
                variations.AddRange(new[] { "april", "apr", "APR", "APRIL" });
                break;
            case "may":
                variations.AddRange(new[] { "may", "MAY" });
                break;
            case "june":
                variations.AddRange(new[] { "june", "jun", "JUN", "JUNE" });
                break;
            case "july":
                variations.AddRange(new[] { "july", "jul", "JUL", "JULY" });
                break;
            case "august":
                variations.AddRange(new[] { "august", "aug", "AUG", "AUGUST" });
                break;
            case "september":
                variations.AddRange(new[] { "september", "sept", "sep", "SEPT", "SEP", "SEPTEMBER" });
                break;
            case "october":
                variations.AddRange(new[] { "october", "oct", "OCT", "OCTOBER" });
                break;
            case "november":
                variations.AddRange(new[] { "november", "nov", "NOV", "NOVEMBER" });
                break;
            case "december":
                variations.AddRange(new[] { "december", "dec", "DEC", "DECEMBER" });
                break;
        }

        return variations;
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
        var fileName = $"rochdale-{month.ToLower()}-{year}.csv";
        var fullPath = Path.Combine(tempPath, fileName);

        using (var fileStream = File.Create(fullPath))
        {
            await response.Content.CopyToAsync(fileStream, cancellationToken);
        }

        _logger.LogInformation("File downloaded successfully: {Path}", fullPath);

        return fullPath;
    }
}