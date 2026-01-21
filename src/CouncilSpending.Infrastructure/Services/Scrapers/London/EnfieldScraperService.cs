using Microsoft.Extensions.Logging;
using CouncilSpending.Application.Interfaces;
using HtmlAgilityPack;

namespace CouncilSpending.Infrastructure.Services.Scrapers.London;

public class EnfieldScraperService : ICouncilScraperService
{
    private readonly ILogger<EnfieldScraperService> _logger;
    private readonly IHttpClientFactory _httpClientFactory;
    private const string BaseUrl = "https://www.enfield.gov.uk/services/business-and-licensing/doing-business-with-the-council/monthly-reports-for-transactions-over-500";

    public EnfieldScraperService(
        ILogger<EnfieldScraperService> logger,
        IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _httpClientFactory = httpClientFactory;
    }

    public bool CanHandle(string councilSlug)
    {
        return councilSlug.Equals("enfield", StringComparison.OrdinalIgnoreCase);
    }

    public async Task<string> ScrapeAsync(
        string month,
        int year,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Scraping Enfield for {Month} {Year}", month, year);

            var downloadUrl = await FindDownloadLink(month, year, cancellationToken);

            if (downloadUrl == null)
                throw new InvalidOperationException($"Could not find file for {month} {year}");

            _logger.LogInformation("Found download URL: {Url}", downloadUrl);

            var fileBytes = await DownloadFileAsync(downloadUrl, cancellationToken);

            var tempPath = Path.Combine(Path.GetTempPath(), "council-spending", $"enfield-{month}-{year}.xlsx");
            Directory.CreateDirectory(Path.GetDirectoryName(tempPath)!);

            await File.WriteAllBytesAsync(tempPath, fileBytes, cancellationToken);

            _logger.LogInformation("Downloaded to: {Path}", tempPath);

            return tempPath;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error scraping Enfield for {Month} {Year}", month, year);
            throw;
        }
    }

   private async Task<string?> FindDownloadLink(string month, int year, CancellationToken cancellationToken)
    {
        using var client = _httpClientFactory.CreateClient();
        
        client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0.0.0 Safari/537.36");
        client.DefaultRequestHeaders.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,*/*;q=0.8");
        client.DefaultRequestHeaders.Add("Accept-Language", "en-GB,en;q=0.9");
  
        client.DefaultRequestHeaders.Add("Referer", "https://www.enfield.gov.uk/");
        client.DefaultRequestHeaders.Add("DNT", "1");
        client.DefaultRequestHeaders.Add("Connection", "keep-alive");
        client.DefaultRequestHeaders.Add("Upgrade-Insecure-Requests", "1");
        client.DefaultRequestHeaders.Add("Sec-Fetch-Dest", "document");
        client.DefaultRequestHeaders.Add("Sec-Fetch-Mode", "navigate");
        client.DefaultRequestHeaders.Add("Sec-Fetch-Site", "none");

        var response = await client.GetAsync(BaseUrl, cancellationToken);
        response.EnsureSuccessStatusCode();

        var html = await response.Content.ReadAsStringAsync(cancellationToken);
        
     
        
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        var searchText = $"{char.ToUpper(month[0])}{month[1..].ToLower()}";

        var links = doc.DocumentNode.SelectNodes("//a[@href]");
        if (links == null)
        {
            _logger.LogWarning("No links found at all!");
            return null;
        }

        _logger.LogInformation("Found {Count} total links", links.Count);

        foreach (var link in links)
        {
            var href = link.GetAttributeValue("href", "");
            var text = link.InnerText.Trim();

            if (text.StartsWith(searchText, StringComparison.OrdinalIgnoreCase) &&
                text.Contains(year.ToString()) &&
                href.Contains(".xlsx", StringComparison.OrdinalIgnoreCase))
            {
                var fullUrl = href.StartsWith("http") ? href : $"https://www.enfield.gov.uk{href}";
                _logger.LogInformation("Found link: {Text} -> {Url}", text, fullUrl);
                return fullUrl;
            }
        }

        _logger.LogWarning("No matching link found");
        return null;
    }
    private async Task<byte[]> DownloadFileAsync(string url, CancellationToken cancellationToken)
    {
        using var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0.0.0 Safari/537.36");
        client.DefaultRequestHeaders.Add("Accept", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet,*/*");
        client.DefaultRequestHeaders.Add("Accept-Language", "en-GB,en;q=0.9");
        client.DefaultRequestHeaders.Add("Referer", BaseUrl);
        client.DefaultRequestHeaders.Add("DNT", "1");
        client.DefaultRequestHeaders.Add("Connection", "keep-alive");
        client.DefaultRequestHeaders.Add("Sec-Fetch-Dest", "document");
        client.DefaultRequestHeaders.Add("Sec-Fetch-Mode", "navigate");
        client.DefaultRequestHeaders.Add("Sec-Fetch-Site", "same-origin");
        var response = await client.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsByteArrayAsync(cancellationToken);
    }
}