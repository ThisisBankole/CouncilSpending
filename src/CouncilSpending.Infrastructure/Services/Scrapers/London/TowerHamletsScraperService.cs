using HtmlAgilityPack;
using Microsoft.Extensions.Logging;
using CouncilSpending.Application.Interfaces;

namespace CouncilSpending.Infrastructure.Services.Scrapers.London;

public class TowerHamletsScraperService : ICouncilScraperService
{
    private readonly ILogger<TowerHamletsScraperService> _logger;
    private readonly IHttpClientFactory _httpClientFactory;
    private const string BaseUrl = "https://www.towerhamlets.gov.uk/lgnl/council_and_democracy/transparency/payments_to_suppliers.aspx";

    public TowerHamletsScraperService(
        ILogger<TowerHamletsScraperService> logger,
        IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _httpClientFactory = httpClientFactory;
    }

    public bool CanHandle(string councilSlug)
    {
        return councilSlug.Equals("tower-hamlets", StringComparison.OrdinalIgnoreCase);
    }

    public async Task<string> ScrapeAsync(
        string month,
        int year,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Scraping Tower Hamlets for {Month} {Year}", month, year);

            var downloadUrl = await FindDownloadLink(month, year, cancellationToken);

            if (downloadUrl == null)
                throw new InvalidOperationException($"Could not find file for {month} {year}");

            _logger.LogInformation("Found download URL: {Url}", downloadUrl);

            var fileBytes = await DownloadFileAsync(downloadUrl, cancellationToken);

            var filePath = Path.Combine(Path.GetTempPath(), "council-spending", $"tower-hamlets-{month}-{year}.csv");
            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

            await File.WriteAllBytesAsync(filePath, fileBytes, cancellationToken);

            var content = await File.ReadAllTextAsync(filePath, cancellationToken);
            var firstLine = content.Split('\n')[0];

            if (!firstLine.Contains("Directorate", StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogInformation("Headers missing, adding them");
                var headers = "Directorate,Service,Division,Responsible Unit,Expense Type,Payment Date,Trans No,Net Amount,Supplier Name";
                content = headers + "\n" + content;
                await File.WriteAllTextAsync(filePath, content, cancellationToken);
            }

            _logger.LogInformation("Downloaded CSV: {Path}", filePath);

            return filePath;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error scraping Tower Hamlets for {Month} {Year}", month, year);
            throw;
        }
    }

    private async Task<string?> FindDownloadLink(string month, int year, CancellationToken cancellationToken)
    {
        using var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");

        var response = await client.GetAsync(BaseUrl, cancellationToken);
        response.EnsureSuccessStatusCode();

        var html = await response.Content.ReadAsStringAsync(cancellationToken);
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        var monthText = char.ToUpper(month[0]) + month.Substring(1).ToLower();
        var shortMonth = monthText.Substring(0, 3);
        var shortYear = (year % 100).ToString("D2");

        var septVariant = monthText.Equals("September", StringComparison.OrdinalIgnoreCase) ? "Sept" : shortMonth;


        _logger.LogInformation("Searching for: {Month} {Year} or {ShortMonth} {ShortYear}", monthText, year, shortMonth, shortYear);



        var links = doc.DocumentNode.SelectNodes("//a[@href]");

        if (links == null) return null;

        foreach (var link in links)
        {
            var href = link.GetAttributeValue("href", "");
            var text = link.InnerText.Trim();
            var title = link.GetAttributeValue("title", "");

            if ((text.Contains($"{monthText} {year}", StringComparison.OrdinalIgnoreCase) ||
                title.Contains($"{shortMonth} {shortYear}", StringComparison.OrdinalIgnoreCase) ||
                title.Contains($"{septVariant} {shortYear}", StringComparison.OrdinalIgnoreCase) ||
                href.Contains($"{shortMonth}-{shortYear}", StringComparison.OrdinalIgnoreCase) ||
                href.Contains($"{septVariant}-{shortYear}", StringComparison.OrdinalIgnoreCase)) &&
                href.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            {
                var fullUrl = href.StartsWith("http")
                    ? href
                    : $"https://www.towerhamlets.gov.uk{href}";

                _logger.LogInformation("Found link: {Url}", fullUrl);
                return fullUrl;
            }
        }

        return null;
    }

    private async Task<byte[]> DownloadFileAsync(string url, CancellationToken cancellationToken)
    {
        using var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");

        var response = await client.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsByteArrayAsync(cancellationToken);
    }
}