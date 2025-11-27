using System.Text;
using HtmlAgilityPack;
using CouncilSpending.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace CouncilSpending.Infrastructure.Services.Scrapers.Manchester;

public class OldhamScraperService : ICouncilScraperService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<OldhamScraperService> _logger;
    private const string BaseUrl = "https://www.oldham.gov.uk";
    private const string SpendingPageUrl = "https://www.oldham.gov.uk/info/200145/budgets_and_spending/1926/council_spending_records";

    public OldhamScraperService(
        ILogger<OldhamScraperService> logger,
        IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _httpClient = httpClientFactory.CreateClient();

        _httpClient.DefaultRequestHeaders.Add("User-Agent", 
        "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/91.0.4472.124 Safari/537.36");
    }

    public bool CanHandle(string councilSlug)
    {
        return councilSlug.Equals("oldham", StringComparison.OrdinalIgnoreCase);
    }

    public async Task<string> ScrapeAsync(
        string month,
        int year,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var quarter = GetQuarterForMonth(month);
            if (quarter == null)
            {
                throw new InvalidOperationException($"Invalid month: {month}");
            }

            _logger.LogInformation("Scraping Oldham for quarter {Quarter} {Year}", quarter, year);

     
            var intermediateUrl = await FindQuarterLinkAsync(quarter, year, cancellationToken);
            if (intermediateUrl == null)
            {
                throw new InvalidOperationException($"Could not find link for quarter {quarter} {year}");
            }

            _logger.LogInformation("Found intermediate page: {Url}", intermediateUrl);

            
            var downloadUrl = await GetDownloadUrlFromIntermediatePage(intermediateUrl, cancellationToken);
            if (downloadUrl == null)
            {
                throw new InvalidOperationException($"Could not find download button on page: {intermediateUrl}");
            }

            _logger.LogInformation("Found download URL: {Url}", downloadUrl);

           
            var localFilePath = await DownloadFileAsync(downloadUrl, quarter, year, cancellationToken);

            _logger.LogInformation("Successfully downloaded file to: {Path}", localFilePath);

            return localFilePath;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error scraping Oldham for {Month} {Year}", month, year);
            throw;
        }
    }

    private string? GetQuarterForMonth(string month)
    {
        var monthLower = month.ToLowerInvariant();
        
        if (monthLower is "april" or "may" or "june") return "Q1";
        if (monthLower is "july" or "august" or "september") return "Q2";
        if (monthLower is "october" or "november" or "december") return "Q3";
        if (monthLower is "january" or "february" or "march") return "Q4";

        return null;
    }

    private async Task<string?> FindQuarterLinkAsync(
        string quarter,
        int year,
        CancellationToken cancellationToken)
    {
        var response = await _httpClient.GetAsync(SpendingPageUrl, cancellationToken);
        response.EnsureSuccessStatusCode();

        var html = await response.Content.ReadAsStringAsync(cancellationToken);
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        var searchPatterns = quarter switch
        {
            "Q1" => new[] { "april", "june" },
            "Q2" => new[] { "july", "september" },
            "Q3" => new[] { "october", "december" },
            "Q4" => new[] { "january", "march" },
            _ => Array.Empty<string>()
        };

        var links = doc.DocumentNode.SelectNodes("//a[@href]");
        if (links == null) return null;

        foreach (var link in links)
        {
            var href = link.GetAttributeValue("href", "");
            var text = link.InnerText.ToLowerInvariant();

            if (searchPatterns.Any(p => text.Contains(p)) && 
                text.Contains(year.ToString()) &&
                (text.Contains("spending") || text.Contains("records")))
            {
                if (href.StartsWith("http"))
                {
                    return href;
                }
                else if (href.StartsWith("/"))
                {
                    return $"{BaseUrl}{href}";
                }
            }
        }

        return null;
    }

    private async Task<string?> GetDownloadUrlFromIntermediatePage(
        string intermediateUrl,
        CancellationToken cancellationToken)
    {
        var response = await _httpClient.GetAsync(intermediateUrl, cancellationToken);
        response.EnsureSuccessStatusCode();

        var html = await response.Content.ReadAsStringAsync(cancellationToken);
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

    
        var downloadLinks = doc.DocumentNode.SelectNodes("//a[contains(@class, 'button--primary')]");
        if (downloadLinks != null)
        {
            foreach (var link in downloadLinks)
            {
                var href = link.GetAttributeValue("href", "");
                var text = link.InnerText.ToLowerInvariant();

                if (text.Contains("download") && href.Contains(".xlsx"))
                {
                    if (href.StartsWith("http"))
                    {
                        return href;
                    }
                    else if (href.StartsWith("/"))
                    {
                        return $"{BaseUrl}{href}";
                    }
                }
            }
        }


        var allLinks = doc.DocumentNode.SelectNodes("//a[@href]");
        if (allLinks != null)
        {
            foreach (var link in allLinks)
            {
                var href = link.GetAttributeValue("href", "");
                if (href.Contains("/download/") && href.EndsWith(".xlsx"))
                {
                    if (href.StartsWith("http"))
                    {
                        return href;
                    }
                    else if (href.StartsWith("/"))
                    {
                        return $"{BaseUrl}{href}";
                    }
                }
            }
        }

        return null;
    }

    private async Task<string> DownloadFileAsync(
        string url,
        string quarter,
        int year,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Downloading file from: {Url}", url);

        var response = await _httpClient.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();

        var tempPath = Path.GetTempPath();
        var fileName = $"oldham-{quarter.ToLower()}-{year}.xlsx";
        var fullPath = Path.Combine(tempPath, fileName);

        using (var fileStream = File.Create(fullPath))
        {
            await response.Content.CopyToAsync(fileStream, cancellationToken);
        }

        return fullPath;
    }
}