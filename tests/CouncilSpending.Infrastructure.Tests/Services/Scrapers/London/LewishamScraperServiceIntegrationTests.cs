using CouncilSpending.Infrastructure.Services.Scrapers.London;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace CouncilSpending.Infrastructure.Tests.Services.Scrapers.London;

/// <summary>
/// Integration tests for LewishamScraperService.
/// These tests make real HTTP calls to the Lewisham council website.
/// They may be slow and can fail if the website is unavailable or its structure changes.
/// </summary>
[Collection("Integration Tests")]
public class LewishamScraperServiceIntegrationTests : IDisposable
{
    private readonly Mock<ILogger<LewishamScraperService>> _mockLogger;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly LewishamScraperService _sut;
    private readonly List<string> _createdFiles;

    public LewishamScraperServiceIntegrationTests()
    {
        _mockLogger = new Mock<ILogger<LewishamScraperService>>();
        _httpClientFactory = new TestHttpClientFactory();
        _sut = new LewishamScraperService(_mockLogger.Object, _httpClientFactory);
        _createdFiles = new List<string>();
    }

    [Theory]
    [InlineData("lewisham")]
    [InlineData("LEWISHAM")]
    [InlineData("Lewisham")]
    public void CanHandle_WithLewishamSlug_ReturnsTrue(string slug)
    {
        // Act
        var result = _sut.CanHandle(slug);

        // Assert
        result.Should().BeTrue();
    }

    [Theory]
    [InlineData("kingston")]
    [InlineData("greenwich")]
    [InlineData("london")]
    [InlineData("manchester")]
    public void CanHandle_WithNonLewishamSlug_ReturnsFalse(string slug)
    {
        // Act
        var result = _sut.CanHandle(slug);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task ScrapeAsync_WithRecentMonth_DownloadsFile()
    {
        // Arrange
        // Use a recent month that is likely to be available
        var month = "april";
        var year = 2025;

        // Act
        var result = await _sut.ScrapeAsync(month, year);
        _createdFiles.Add(result);

        // Assert
        result.Should().NotBeNullOrEmpty();
        result.Should().Contain($"lewisham-{month}-{year}.csv");
        File.Exists(result).Should().BeTrue();

        var fileInfo = new FileInfo(result);
        fileInfo.Length.Should().BeGreaterThan(0, "the downloaded file should not be empty");

        // Verify the file contains CSV data
        var firstLine = await File.ReadAllLinesAsync(result).ContinueWith(t => t.Result.FirstOrDefault());
        firstLine.Should().NotBeNullOrEmpty("CSV file should have content");
    }

    [Fact]
    public async Task ScrapeAsync_WithOldMonth_ThrowsInvalidOperationException()
    {
        // Arrange
        // Use a very old date that definitely won't be available
        var month = "january";
        var year = 2010;

        // Act
        var act = async () => await _sut.ScrapeAsync(month, year);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"Could not find file for {month} {year}");
    }

    [Fact]
    public async Task ScrapeAsync_WithInvalidMonth_ThrowsException()
    {
        // Arrange
        var invalidMonth = "notamonth";
        var year = 2025;

        // Act
        var act = async () => await _sut.ScrapeAsync(invalidMonth, year);

        // Assert
        // This may throw different exceptions depending on how the service handles invalid input
        await act.Should().ThrowAsync<Exception>();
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
    public async Task ScrapeAsync_MultipleCalls_CreatesMultipleFiles()
    {
        // Arrange
        var month1 = "february";
        var year1 = 2025;
        var month2 = "march";
        var year2 = 2025;

        // Act
        var result1 = await _sut.ScrapeAsync(month1, year1);
        _createdFiles.Add(result1);

        var result2 = await _sut.ScrapeAsync(month2, year2);
        _createdFiles.Add(result2);

        // Assert
        result1.Should().NotBe(result2);
        File.Exists(result1).Should().BeTrue();
        File.Exists(result2).Should().BeTrue();
    }

    [Theory]
    [InlineData("january", 2025)]
    [InlineData("february", 2025)]
    [InlineData("march", 2025)]
    public async Task ScrapeAsync_WithDifferentMonths_CreatesCorrectlyNamedFiles(string month, int year)
    {
        // Act
        var result = await _sut.ScrapeAsync(month, year);
        _createdFiles.Add(result);

        // Assert
        result.Should().Contain($"lewisham-{month}-{year}.csv");
        File.Exists(result).Should().BeTrue();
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

        // Lewisham spending data should be at least 1KB (to ensure we got actual data, not an error page)
        fileInfo.Length.Should().BeGreaterThan(1024, "file should contain substantial data");

        // But shouldn't be unreasonably large (e.g., more than 50MB would be suspicious)
        fileInfo.Length.Should().BeLessThan(50 * 1024 * 1024, "file should not be suspiciously large");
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
