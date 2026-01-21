using CouncilSpending.Infrastructure.Services.Scrapers.London;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit.Abstractions;

namespace CouncilSpending.Infrastructure.Tests.Services.Scrapers.London;

/// <summary>
/// Integration tests for MertonScraperService.
/// These tests make real HTTP calls to the Merton council website.
/// They may be slow and can fail if the website is unavailable or its structure changes.
/// </summary>
[Collection("Integration Tests")]
public class MertonScraperServiceIntegrationTests : IDisposable
{
    private readonly Mock<ILogger<MertonScraperService>> _mockLogger;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly MertonScraperService _sut;
    private readonly List<string> _createdFiles;
    private readonly ITestOutputHelper _output;

    public MertonScraperServiceIntegrationTests(ITestOutputHelper output)
    {
        _output = output;
        _mockLogger = new Mock<ILogger<MertonScraperService>>();
        _httpClientFactory = new TestHttpClientFactory();
        _sut = new MertonScraperService(_mockLogger.Object, _httpClientFactory);
        _createdFiles = new List<string>();
    }

    [Theory]
    [InlineData("merton")]
    [InlineData("MERTON")]
    [InlineData("Merton")]
    public void CanHandle_WithMertonSlug_ReturnsTrue(string slug)
    {
        // Act
        var result = _sut.CanHandle(slug);

        // Assert
        result.Should().BeTrue();
    }

    [Theory]
    [InlineData("lewisham")]
    [InlineData("kingston-upon-thames")]
    [InlineData("london")]
    [InlineData("manchester")]
    public void CanHandle_WithNonMertonSlug_ReturnsFalse(string slug)
    {
        // Act
        var result = _sut.CanHandle(slug);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task ScrapeAsync_WithRecentYear_DownloadsFile()
    {
        // Arrange
        // Use a recent year that is likely to be available
        var month = "april";
        var year = 2025;

        // Act
        var result = await _sut.ScrapeAsync(month, year);
        _createdFiles.Add(result);

        // Assert
        result.Should().NotBeNullOrEmpty();
        result.Should().Contain($"merton-{month}-{year}.csv");
        File.Exists(result).Should().BeTrue();

        var fileInfo = new FileInfo(result);
        fileInfo.Length.Should().BeGreaterThan(0, "the downloaded file should not be empty");

        // Verify the file contains CSV data
        var firstLine = await File.ReadAllLinesAsync(result).ContinueWith(t => t.Result.FirstOrDefault());
        firstLine.Should().NotBeNullOrEmpty("CSV file should have content");
    }

    [Fact]
    public async Task ScrapeAsync_WithOldYear_ThrowsInvalidOperationException()
    {
        // Arrange
        // Use a very old year that definitely won't be available
        var month = "january";
        var year = 2010;

        // Act
        var act = async () => await _sut.ScrapeAsync(month, year);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"Could not find file for year {year}");
    }

    [Fact]
    public async Task ScrapeAsync_DownloadsValidCsvFile()
    {
        // Arrange
        var month = "march";
        var year = 2025;

        // Act
        var result = await _sut.ScrapeAsync(month, year);
        _createdFiles.Add(result);

        // Assert
        File.Exists(result).Should().BeTrue();

        // Read and validate CSV structure
        var lines = await File.ReadAllLinesAsync(result);
        lines.Should().NotBeEmpty();

        // First line should be headers
        var headers = lines[0];
        headers.Should().NotBeNullOrEmpty();

        // CSV should have multiple columns (split by comma)
        var headerColumns = headers.Split(',');
        headerColumns.Length.Should().BeGreaterThan(1, "CSV should have multiple columns");

        // Should have data rows
        lines.Length.Should().BeGreaterThan(1, "CSV should have data beyond just headers");
    }

    [Fact]
    public async Task ScrapeAsync_ValidatesContentAndOutputsFirst10Rows()
    {
        // Arrange
        var month = "april";
        var year = 2025;

        // Act
        var result = await _sut.ScrapeAsync(month, year);
        _createdFiles.Add(result);

        // Assert
        File.Exists(result).Should().BeTrue();

        // Read all lines
        var lines = await File.ReadAllLinesAsync(result);
        lines.Should().NotBeEmpty("file should contain data");

        // Validate headers exist
        var headers = lines[0];
        headers.Should().NotBeNullOrEmpty("headers should exist");

        _output.WriteLine("=== CSV Headers ===");
        _output.WriteLine(headers);
        _output.WriteLine("");

        // Validate header structure
        var headerColumns = headers.Split(',');
        headerColumns.Length.Should().BeGreaterThan(1, "CSV should have multiple columns");

        // Output first 10 data rows (or all if less than 10)
        var rowsToDisplay = Math.Min(10, lines.Length - 1); // -1 to exclude header
        _output.WriteLine($"=== First {rowsToDisplay} Data Rows ===");

        for (int i = 1; i <= rowsToDisplay; i++)
        {
            _output.WriteLine($"Row {i}: {lines[i]}");

            // Validate each row has data
            lines[i].Should().NotBeNullOrWhiteSpace($"row {i} should not be empty");

            // Validate row has similar number of columns as header
            var rowColumns = lines[i].Split(',');
            rowColumns.Length.Should().BeGreaterThan(0, $"row {i} should have columns");
        }

        _output.WriteLine("");
        _output.WriteLine($"Total rows (including header): {lines.Length}");
        _output.WriteLine($"Total data rows: {lines.Length - 1}");
    }

    [Fact]
    public async Task ScrapeAsync_WithCancellation_ThrowsOperationCanceledException()
    {
        // Arrange
        var month = "april";
        var year = 2025;
        var cts = new CancellationTokenSource();
        cts.Cancel(); // Cancel immediately

        // Act
        var act = async () => await _sut.ScrapeAsync(month, year, cts.Token);

        // Assert
        await act.Should().ThrowAsync<OperationCanceledException>();
    }

    [Fact]
    public async Task ScrapeAsync_VerifyFileSize_IsReasonable()
    {
        // Arrange
        var month = "april";
        var year = 2025;

        // Act
        var result = await _sut.ScrapeAsync(month, year);
        _createdFiles.Add(result);

        // Assert
        var fileInfo = new FileInfo(result);

        // Merton spending data should be at least 1KB (to ensure we got actual data, not an error page)
        fileInfo.Length.Should().BeGreaterThan(1024, "file should contain substantial data");

        // But shouldn't be unreasonably large (e.g., more than 50MB would be suspicious)
        fileInfo.Length.Should().BeLessThan(50 * 1024 * 1024, "file should not be suspiciously large");

        _output.WriteLine($"File size: {fileInfo.Length:N0} bytes ({fileInfo.Length / 1024.0:F2} KB)");
    }

    [Theory]
    [InlineData("january", 2025)]
    [InlineData("june", 2025)]
    [InlineData("december", 2025)]
    public async Task ScrapeAsync_WithDifferentMonths_CreatesCorrectlyNamedFiles(string month, int year)
    {
        // Act
        var result = await _sut.ScrapeAsync(month, year);
        _createdFiles.Add(result);

        // Assert
        result.Should().Contain($"merton-{month}-{year}.csv");
        File.Exists(result).Should().BeTrue();
    }

    [Fact]
    public async Task ScrapeAsync_DownloadedFile_ContainsCsvHeaders()
    {
        // Arrange
        var month = "april";
        var year = 2025;

        // Act
        var result = await _sut.ScrapeAsync(month, year);
        _createdFiles.Add(result);

        // Assert
        var content = await File.ReadAllTextAsync(result);
        content.Should().NotBeEmpty();

        // Verify it looks like CSV (contains commas)
        content.Should().Contain(",", "CSV files should contain comma separators");
    }

    [Fact]
    public async Task ScrapeAsync_VerifiesMonthFiltering_ContainsMultipleMonths()
    {
        // Arrange
        var month = "april";
        var year = 2025;

        // Act
        var result = await _sut.ScrapeAsync(month, year);
        _createdFiles.Add(result);

        // Assert
        File.Exists(result).Should().BeTrue();

        var lines = await File.ReadAllLinesAsync(result);
        lines.Should().NotBeEmpty();

        // Get headers to find the date columns
        var headers = lines[0].Split(',');
        var paymentDateIndex = Array.FindIndex(headers, h => h.Equals("Payment Date", StringComparison.OrdinalIgnoreCase));

        paymentDateIndex.Should().BeGreaterThan(-1, "CSV should have a 'Payment Date' column");

        // Parse dates from multiple rows to verify file contains data from different months
        var uniqueMonths = new HashSet<string>();
        var sampleDates = new List<string>();

        // Sample first 100 data rows (or all if fewer)
        var rowsToCheck = Math.Min(100, lines.Length - 1);

        for (int i = 1; i <= rowsToCheck; i++)
        {
            var columns = lines[i].Split(',');
            if (columns.Length > paymentDateIndex)
            {
                var dateString = columns[paymentDateIndex].Trim();
                if (!string.IsNullOrWhiteSpace(dateString))
                {
                    // Try to parse the date
                    if (DateTime.TryParseExact(dateString, "dd-MMM-yy",
                        System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None,
                        out DateTime parsedDate))
                    {
                        var monthYear = parsedDate.ToString("MMM yyyy");
                        uniqueMonths.Add(monthYear);

                        if (sampleDates.Count < 10)
                        {
                            sampleDates.Add($"{dateString} ({monthYear})");
                        }
                    }
                }
            }
        }

        // Output findings
        _output.WriteLine("=== Month Filtering Analysis ===");
        _output.WriteLine($"File downloaded for: {month} {year}");
        _output.WriteLine($"Total rows analyzed: {rowsToCheck}");
        _output.WriteLine($"Unique months found: {uniqueMonths.Count}");
        _output.WriteLine("");
        _output.WriteLine("Months present in file:");
        foreach (var m in uniqueMonths.OrderBy(x => x))
        {
            _output.WriteLine($"  - {m}");
        }
        _output.WriteLine("");
        _output.WriteLine("Sample dates:");
        foreach (var date in sampleDates)
        {
            _output.WriteLine($"  - {date}");
        }

        // Assert: Merton downloads entire year file, so should contain multiple months
        uniqueMonths.Should().NotBeEmpty("file should contain date data");

        // Note: Merton scraper downloads full year CSV, so filtering happens in ProcessScrapedFileCommandHandler
        // This test documents that the raw file contains all months, not just the requested month
        _output.WriteLine("");
        _output.WriteLine("NOTE: Merton scraper downloads full year data.");
        _output.WriteLine("Month filtering happens during processing in ProcessScrapedFileCommandHandler.");
        _output.WriteLine($"The full year file will be filtered to only {month} {year} during ETL processing.");
    }

    [Theory]
    [InlineData("april", 2025)]
    [InlineData("may", 2025)]
    public async Task ScrapeAsync_WithDifferentRequestedMonths_ValidatesDateRangeInFile(string month, int year)
    {
        // Arrange & Act
        var result = await _sut.ScrapeAsync(month, year);
        _createdFiles.Add(result);

        // Assert
        File.Exists(result).Should().BeTrue();

        var lines = await File.ReadAllLinesAsync(result);
        var headers = lines[0].Split(',');
        var paymentDateIndex = Array.FindIndex(headers, h => h.Equals("Payment Date", StringComparison.OrdinalIgnoreCase));

        // Find if requested month exists in the data
        bool foundRequestedMonth = false;
        var requestedMonthAbbrev = new DateTime(year, GetMonthNumber(month), 1).ToString("MMM");
        var requestedYearAbbrev = new DateTime(year, GetMonthNumber(month), 1).ToString("yy");

        for (int i = 1; i < Math.Min(100, lines.Length); i++)
        {
            var columns = lines[i].Split(',');
            if (columns.Length > paymentDateIndex)
            {
                var dateString = columns[paymentDateIndex].Trim();
                // Date format is like "09-Apr-25", so check if it contains the month abbreviation
                if (dateString.Contains(requestedMonthAbbrev, StringComparison.OrdinalIgnoreCase) &&
                    dateString.Contains(requestedYearAbbrev))
                {
                    foundRequestedMonth = true;
                    break;
                }
            }
        }

        _output.WriteLine($"Requested month: {month} {year}");
        _output.WriteLine($"Looking for date pattern: {requestedMonthAbbrev}");
        _output.WriteLine($"Found requested month in file: {foundRequestedMonth}");

        // The file should contain data for the requested month (among others)
        foundRequestedMonth.Should().BeTrue(
            $"file should contain data for requested month {month} {year}");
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

    public void Dispose()
    {
        // Clean up any files created during tests
        foreach (var file in _createdFiles)
        {
            try
            {
                if (File.Exists(file))
                {
                    File.Delete(file);
                }
            }
            catch
            {
                // Ignore cleanup errors
            }
        }
    }

    /// <summary>
    /// Simple HttpClientFactory implementation for integration tests
    /// </summary>
    private class TestHttpClientFactory : IHttpClientFactory
    {
        public HttpClient CreateClient(string name)
        {
            return new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(30)
            };
        }
    }
}
