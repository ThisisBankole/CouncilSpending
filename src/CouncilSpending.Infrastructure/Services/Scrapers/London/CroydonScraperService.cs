using Microsoft.Extensions.Logging;
using CouncilSpending.Application.Interfaces;
using HtmlAgilityPack;
using OfficeOpenXml;

namespace CouncilSpending.Infrastructure.Services.Scrapers.London;

public class CroydonScraperService : ICouncilScraperService
{
    private readonly ILogger<CroydonScraperService> _logger;
    private readonly IHttpClientFactory _httpClientFactory;
    private const string BaseUrl = "https://www.croydon.gov.uk/council-and-elections/budgets-and-spending/accounts-and-payments/payments-over-ps500";

    public CroydonScraperService(
        ILogger<CroydonScraperService> logger,
        IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _httpClientFactory = httpClientFactory;
    }

    public bool CanHandle(string councilSlug)
    {
        return councilSlug.Equals("croydon", StringComparison.OrdinalIgnoreCase);
    }

    public async Task<string> ScrapeAsync(
        string month,
        int year,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Scraping Croydon for {Month} {Year}", month, year);

            var pageUrl = $"{BaseUrl}/{year}";
            var downloadUrl = await FindDownloadLink(pageUrl, month, year, cancellationToken);

            if (downloadUrl == null)
                throw new InvalidOperationException($"Could not find file for {month} {year}");

            _logger.LogInformation("Found download URL: {Url}", downloadUrl);

            var fileBytes = await DownloadFileAsync(downloadUrl, cancellationToken);

            var tempPath = Path.Combine(Path.GetTempPath(), "council-spending", $"croydon-{month}-{year}.xlsx");
            Directory.CreateDirectory(Path.GetDirectoryName(tempPath)!);

            await File.WriteAllBytesAsync(tempPath, fileBytes, cancellationToken);

            _logger.LogInformation("Downloaded to: {Path}", tempPath);

            // Parse and skip junk rows in the scraper
            using var package = new ExcelPackage(new FileInfo(tempPath));
            var worksheet = package.Workbook.Worksheets[0];
            
            // Find header row
            int headerRow = 0;
            for (int row = 1; row <= 20; row++)
            {
                if (worksheet.Cells[row, 1].Text?.Trim() == "Payment Date")
                {
                    headerRow = row;
                    break;
                }
            }

            if (headerRow == 0)
                throw new InvalidOperationException("Could not find 'Payment Date' header");

            // Create clean file with only data rows
            var cleanPath = Path.Combine(Path.GetTempPath(), "council-spending", $"croydon-clean-{month}-{year}.xlsx");
            using var cleanPackage = new ExcelPackage();
            var cleanSheet = cleanPackage.Workbook.Worksheets.Add("Data");

            // Copy headers
            for (int col = 1; col <= worksheet.Dimension.End.Column; col++)
                cleanSheet.Cells[1, col].Value = worksheet.Cells[headerRow, col].Value;

            // Copy data rows
            int cleanRow = 2;
            for (int row = headerRow + 1; row <= worksheet.Dimension.End.Row; row++)
            {
                for (int col = 1; col <= worksheet.Dimension.End.Column; col++)
                    cleanSheet.Cells[cleanRow, col].Value = worksheet.Cells[row, col].Value;
                cleanRow++;
            }

            cleanPackage.SaveAs(new FileInfo(cleanPath));

            // Delete original
            File.Delete(tempPath);

            return cleanPath;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error scraping Croydon for {Month} {Year}", month, year);
            throw;
        }
    }

    private async Task<string?> FindDownloadLink(string pageUrl, string month, int year, CancellationToken cancellationToken)
    {
        using var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");

        var response = await client.GetAsync(pageUrl, cancellationToken);
        response.EnsureSuccessStatusCode();

        var html = await response.Content.ReadAsStringAsync(cancellationToken);
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        var searchText = $"{char.ToUpper(month[0])}{month[1..]}";
        _logger.LogInformation("Searching for link containing: {SearchText}", searchText);

        var links = doc.DocumentNode.SelectNodes("//a[@href]");
        if (links == null) return null;

        foreach (var link in links)
        {
            var href = link.GetAttributeValue("href", "");
            var text = link.InnerText.Trim();

            if (text.Contains(searchText, StringComparison.OrdinalIgnoreCase) && 
                (href.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) || 
                 href.EndsWith(".xls", StringComparison.OrdinalIgnoreCase)))
            {
                var fullUrl = href.StartsWith("http") ? href : $"https://www.croydon.gov.uk{href}";
                _logger.LogInformation("Found link: {Text} -> {Url}", text, fullUrl);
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