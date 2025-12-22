using Microsoft.Extensions.Logging;
using CouncilSpending.Application.Interfaces;
using HtmlAgilityPack;
using System.Text.RegularExpressions;

namespace CouncilSpending.Infrastructure.Services.Scrapers.London;

public class HackneyScraperService : ICouncilScraperService
{
    private readonly ILogger<HackneyScraperService> _logger;
    private readonly IHttpClientFactory _httpClientFactory;
    private const string BaseUrl = "https://hackney.gov.uk/budget-supplier-payments";

    public HackneyScraperService(
        ILogger<HackneyScraperService> logger,
        IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _httpClientFactory = httpClientFactory;
    }

    public bool CanHandle(string councilSlug)
    {
        return councilSlug.Equals("hackney", StringComparison.OrdinalIgnoreCase);
    }

    public async Task<string> ScrapeAsync(
        string month,
        int year,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Scraping Hackney for {Month} {Year}", month, year);

            var googleDriveUrl = await FindGoogleDriveLink(month, year, cancellationToken);

            if (googleDriveUrl == null)
                throw new InvalidOperationException($"Could not find Google Drive file for {month} {year}");

            _logger.LogInformation("Found Google Drive URL: {Url}", googleDriveUrl);

            // Extract file ID from Google Drive URL
            var fileId = ExtractGoogleDriveFileId(googleDriveUrl);
            
            if (fileId == null)
                throw new InvalidOperationException($"Could not extract file ID from URL: {googleDriveUrl}");

            _logger.LogInformation("Extracted file ID: {FileId}", fileId);

            // Convert to direct download URL
            var downloadUrl = $"https://drive.google.com/uc?export=download&id={fileId}";
            _logger.LogInformation("Download URL: {Url}", downloadUrl);

            var fileBytes = await DownloadFileAsync(downloadUrl, cancellationToken);

            var tempPath = Path.Combine(Path.GetTempPath(), "council-spending", $"hackney-{month}-{year}.csv");
            Directory.CreateDirectory(Path.GetDirectoryName(tempPath)!);

            await File.WriteAllBytesAsync(tempPath, fileBytes, cancellationToken);

            _logger.LogInformation("Downloaded to: {Path}", tempPath);

            return tempPath;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error scraping Hackney for {Month} {Year}", month, year);
            throw;
        }
    }

    private async Task<string?> FindGoogleDriveLink(string month, int year, CancellationToken cancellationToken)
    {
        using var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");

        var response = await client.GetAsync(BaseUrl, cancellationToken);
        response.EnsureSuccessStatusCode();

        var html = await response.Content.ReadAsStringAsync(cancellationToken);
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        var searchText = $"{char.ToUpper(month[0])}{month[1..].ToLower()}";
        _logger.LogInformation("Searching for: {SearchText} {Year}", searchText, year);

        var links = doc.DocumentNode.SelectNodes("//a[@href]");
        if (links == null) return null;

        foreach (var link in links)
        {
            var href = link.GetAttributeValue("href", "");
            var text = link.InnerText.Trim();

            // Look for Google Drive links with month and year
            if (text.Contains(searchText, StringComparison.OrdinalIgnoreCase) &&
                text.Contains(year.ToString()) &&
                href.Contains("drive.google.com") &&
                text.Contains("CSV", StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogInformation("Found link: {Text} -> {Url}", text, href);
                return href;
            }
        }

        return null;
    }

    private string? ExtractGoogleDriveFileId(string url)
    {
        // Pattern: https://drive.google.com/file/d/FILE_ID/view
        var match = Regex.Match(url, @"drive\.google\.com/file/d/([^/]+)");
        
        if (match.Success)
            return match.Groups[1].Value;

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