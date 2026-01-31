using HtmlAgilityPack;
using Microsoft.Extensions.Logging;
using CouncilSpending.Application.Interfaces;

namespace CouncilSpending.Infrastructure.Services.Scrapers.Manchester;

public class ManchesterScraperService : ICouncilScraperService
{
    private readonly ILogger<ManchesterScraperService> _logger;
    private readonly HttpClient _httpClient;
    private const string BaseUrl = "https://www.manchester.gov.uk/downloads/500397/current_expenditure_exceeding_500_download";
    private const string ArchiveUrl = "https://www.manchester.gov.uk/downloads/500411/archived_expenditure_exceeding_500_download";

    public ManchesterScraperService(
        ILogger<ManchesterScraperService> logger,
        IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _httpClient = httpClientFactory.CreateClient();
    }

    public bool CanHandle(string councilSlug)
    {
        return councilSlug.Equals("manchester", StringComparison.OrdinalIgnoreCase);
    }

    public async Task<string> ScrapeAsync(
        string month,
        int year,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation(
                "Starting Manchester scrape for {Month} {Year}",
                month,
                year);

            _logger.LogInformation("Checking main page for {Month} {Year}", month, year);
            var html = await DownloadPageAsync(BaseUrl, cancellationToken);
            var downloadUrl = FindDownloadLink(html, month, year);


            if (string.IsNullOrEmpty(downloadUrl))
            {
                _logger.LogInformation("Not found on main page, checking archive for {Month} {Year}", month, year);
                html = await DownloadPageAsync(ArchiveUrl, cancellationToken);
                downloadUrl = FindDownloadLink(html, month, year);
            }

            if (string.IsNullOrEmpty(downloadUrl))
            {
                throw new InvalidOperationException(
                    $"Could not find download link for {month} {year} on main or archive page");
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
                "Error scraping Manchester for {Month} {Year}",
                month,
                year);
            throw;
        }
    }

    private async Task<string> DownloadPageAsync(string url, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Downloading page: {Url}", url);

        var request = new HttpRequestMessage(HttpMethod.Get, url);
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


        var monthName = char.ToUpper(month[0]) + month.Substring(1);


        var shortYear = (year % 100).ToString("D2");


        var nextShortYear = ((year + 1) % 100).ToString("D2");


        var searchPattern1 = $"{monthName} {shortYear}/{nextShortYear}";
        var searchPattern2 = $"{monthName} {year}";

        _logger.LogInformation("Searching for link containing: '{Pattern1}' or '{Pattern2}'",
            searchPattern1, searchPattern2);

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

            if ((href.Contains(".xlsx", StringComparison.OrdinalIgnoreCase) ||
                 href.Contains(".xls", StringComparison.OrdinalIgnoreCase) ||
                 href.Contains(".csv", StringComparison.OrdinalIgnoreCase)) &&
                (text.Contains(searchPattern1, StringComparison.OrdinalIgnoreCase) ||
                 text.Contains(searchPattern2, StringComparison.OrdinalIgnoreCase)))
            {
                if (!href.StartsWith("http"))
                {
                    href = new Uri(new Uri(BaseUrl), href).ToString();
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
        var tempDir = Path.Combine(Path.GetTempPath(), "council-spending");
        Directory.CreateDirectory(tempDir);

     
        var extension = url.EndsWith(".csv", StringComparison.OrdinalIgnoreCase) ? ".csv" : ".xlsx";
        var filename = $"manchester-{month}-{year}{extension}";
        var localPath = Path.Combine(tempDir, filename);

        _logger.LogInformation("Downloading file from {Url} to {Path}", url, localPath);

        var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");

        var response = await _httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        await using var fileStream = File.Create(localPath);
        await response.Content.CopyToAsync(fileStream, cancellationToken);

        _logger.LogInformation("File downloaded successfully: {Path}, Size: {Size} bytes",
            localPath, new FileInfo(localPath).Length);

        return localPath;
    }
}