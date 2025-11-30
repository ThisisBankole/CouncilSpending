using Microsoft.Extensions.Logging;
using CouncilSpending.Application.Interfaces;

namespace CouncilSpending.Infrastructure.Services.Scrapers.London;

public class CamdenScraperService : ICouncilScraperService
{
    private readonly ILogger<CamdenScraperService> _logger;
    private readonly IHttpClientFactory _httpClientFactory;
    private const string BaseUrl = "https://opendata.camden.gov.uk/api/v3/views/3ixw-qvb8/query.csv";
    private const string AppToken = "antRXzAqVY1iJ387F1nPXAZQN";

    public CamdenScraperService(
        ILogger<CamdenScraperService> logger,
        IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _httpClientFactory = httpClientFactory;
    }

    public bool CanHandle(string councilSlug)
    {
        return councilSlug.Equals("camden", StringComparison.OrdinalIgnoreCase);
    }

    public async Task<string> ScrapeAsync(
        string month,
        int year,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Scraping Camden for {Month} {Year}", month, year);

            var (startDate, endDate) = GetMonthDateRange(month, year);
            
            _logger.LogInformation("Date range: {Start} to {End}", startDate, endDate);

            var allRows = new List<string>();
            var pageNumber = 1;
            var totalRecords = 0;

            while (true)
            {
                _logger.LogInformation("Fetching page {Page}", pageNumber);

                var url = BuildUrl(startDate, endDate, pageNumber);
                var csv = await DownloadPageAsync(url, cancellationToken);

                if (string.IsNullOrEmpty(csv))
                {
                    _logger.LogInformation("Empty response, stopping pagination");
                    break;
                }

                var lines = csv.Split('\n', StringSplitOptions.RemoveEmptyEntries);

                if (lines.Length <= 1)
                {
                    _logger.LogInformation("No data rows, stopping pagination");
                    break;
                }

                if (pageNumber == 1)
                {
                    allRows.AddRange(lines);
                    totalRecords = lines.Length - 1;
                }
                else
                {
                    allRows.AddRange(lines.Skip(1));
                    totalRecords += lines.Length - 1;
                }

                _logger.LogInformation("Page {Page} fetched: {Rows} rows", pageNumber, lines.Length - 1);

                if (lines.Length < 1001)
                {
                    _logger.LogInformation("Last page reached (fewer than 1000 rows)");
                    break;
                }

                pageNumber++;
            }

            _logger.LogInformation("Total records fetched: {Total}", totalRecords);

            var tempPath = Path.Combine(Path.GetTempPath(), "council-spending", $"camden-{month}-{year}.csv");
            var directory = Path.GetDirectoryName(tempPath);
            
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            await File.WriteAllTextAsync(tempPath, string.Join('\n', allRows), cancellationToken);

            _logger.LogInformation("Downloaded to: {Path}", tempPath);

            return tempPath;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error scraping Camden for {Month} {Year}", month, year);
            throw;
        }
    }

    private string BuildUrl(DateTime startDate, DateTime endDate, int pageNumber)
    {
        var query = $"SELECT * WHERE payment_date BETWEEN '{startDate:yyyy-MM-dd}T00:00:00.000' AND '{endDate:yyyy-MM-dd}T23:59:59.999'";
        
        var encodedQuery = Uri.EscapeDataString(query);
        
        return $"{BaseUrl}?pageNumber={pageNumber}&pageSize=1000&app_token={AppToken}&query={encodedQuery}";
    }

    private async Task<string> DownloadPageAsync(string url, CancellationToken cancellationToken)
    {
        using var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");

        var response = await client.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync(cancellationToken);
    }

    private (DateTime startDate, DateTime endDate) GetMonthDateRange(string month, int year)
    {
        var monthNumber = GetMonthNumber(month);
        var startDate = new DateTime(year, monthNumber, 1);
        var endDate = startDate.AddMonths(1).AddDays(-1);

        return (startDate, endDate);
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
}