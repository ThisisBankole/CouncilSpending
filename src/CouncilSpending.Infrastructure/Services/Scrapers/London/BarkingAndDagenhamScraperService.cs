using Microsoft.Extensions.Logging;
using CouncilSpending.Application.Interfaces;

namespace CouncilSpending.Infrastructure.Services.Scrapers.London;

public class BarkingAndDagenhamScraperService : ICouncilScraperService
{
    private readonly ILogger<BarkingAndDagenhamScraperService> _logger;
    private readonly HttpClient _httpClient;

    public BarkingAndDagenhamScraperService(
        ILogger<BarkingAndDagenhamScraperService> logger,
        IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _httpClient = httpClientFactory.CreateClient();
    }

    public bool CanHandle(string councilSlug)
    {
        return councilSlug.Equals("barking-and-dagenham", StringComparison.OrdinalIgnoreCase);
    }

    public async Task<string> ScrapeAsync(
        string month,
        int year,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Scraping Barking and Dagenham for {Month} {Year}", month, year);

            var fileBytes = await TryDownloadFile(month, year, cancellationToken);
            
            // Remove first line (title row)
            var lines = System.Text.Encoding.UTF8.GetString(fileBytes).Split('\n');
            var cleanedContent = string.Join('\n', lines.Skip(1));
            var cleanedBytes = System.Text.Encoding.UTF8.GetBytes(cleanedContent);
            
            var tempPath = Path.Combine(Path.GetTempPath(), "council-spending", $"barking-and-dagenham-{month}-{year}.csv");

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
            _logger.LogError(ex, "Error scraping Barking and Dagenham for {Month} {Year}", month, year);
            throw;
        }
    }

    private async Task<byte[]> TryDownloadFile(string month, int year, CancellationToken cancellationToken)
    {
        var monthNum = GetMonthNumber(month);
        var nextMonthNum = monthNum == 12 ? 1 : monthNum + 1;
        var directoryYear = monthNum == 12 ? year + 1 : year;
        var directory = $"{directoryYear}-{nextMonthNum:D2}";
        
        var monthName = $"{char.ToUpper(month[0])}{month[1..]}";
        
        // Try THREE URL patterns (with space, without space, with dash)
        var urls = new[]
        {
            $"https://www.lbbd.gov.uk/sites/default/files/{directory}/Amounts%20paid%20{monthName}%20{year}%20%28CSV%29.csv",
            $"https://www.lbbd.gov.uk/sites/default/files/{directory}/Amounts%20paid{monthName}%20{year}%20%28CSV%29.csv",
            $"https://www.lbbd.gov.uk/sites/default/files/{directory}/Amounts%20paid%20-%20{monthName}%20{year}%20%28CSV%29.csv"
        };
        
        foreach (var url in urls)
        {
            try
            {
                _logger.LogInformation("Trying URL: {Url}", url);
                var fileBytes = await DownloadFileAsync(url, cancellationToken);
                _logger.LogInformation("Successfully downloaded from: {Url}", url);
                return fileBytes;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to download from URL: {Url}", url);
            }
        }
        
        throw new InvalidOperationException($"Could not download file for {month} {year} from any URL pattern");
    }

    private int GetMonthNumber(string month)
    {
        return month.ToLower() switch
        {
            "january" => 1,
            "february" => 2,
            "march" => 3,
            "april" => 4,
            "may" => 5,
            "june" => 6,
            "july" => 7,
            "august" => 8,
            "september" => 9,
            "october" => 10,
            "november" => 11,
            "december" => 12,
            _ => throw new ArgumentException($"Invalid month: {month}")
        };
    }

    private async Task<byte[]> DownloadFileAsync(string url, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Downloading file: {Url}", url);

        // Add random delay to appear more human
        await Task.Delay(Random.Shared.Next(1000, 3000), cancellationToken);

        var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");
        request.Headers.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8");
        request.Headers.Add("Accept-Language", "en-GB,en;q=0.9");
        request.Headers.Add("Referer", "https://www.lbbd.gov.uk/council-and-democracy/performance-and-spending/corporate-procurement/payments-over-ps250-and-ps500");
        request.Headers.Add("Sec-Fetch-Dest", "document");
        request.Headers.Add("Sec-Fetch-Mode", "navigate");
        request.Headers.Add("Sec-Fetch-Site", "same-origin");

        var response = await _httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var fileBytes = await response.Content.ReadAsByteArrayAsync(cancellationToken);
        _logger.LogInformation("File downloaded, size: {Size} bytes", fileBytes.Length);

        return fileBytes;
    }
}