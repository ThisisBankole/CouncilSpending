using CouncilSpending.Infrastructure.Services.Scrapers.London;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace CouncilSpending.Infrastructure.Tests.Services.Scrapers.London;

/// <summary>
/// Integration tests for KingstonUponThamesScraperService.
/// These tests make real HTTP calls to the Kingston council website.
/// They may be slow and can fail if the website is unavailable or its structure changes.
/// </summary>
[Collection("Integration Tests")]
public class KingstonUponThamesScraperServiceIntegrationTests : IDisposable
{
    private readonly Mock<ILogger<KingstonUponThamesScraperService>> _mockLogger;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly KingstonUponThamesScraperService _sut;
    private readonly List<string> _createdFiles;

    public KingstonUponThamesScraperServiceIntegrationTests()
    {
        _mockLogger = new Mock<ILogger<KingstonUponThamesScraperService>>();
        _httpClientFactory = new TestHttpClientFactory();
        _sut = new KingstonUponThamesScraperService(_mockLogger.Object, _httpClientFactory);
        _createdFiles = new List<string>();
    }

    [Theory]
    [InlineData("kingston-upon-thames")]
    [InlineData("KINGSTON-UPON-THAMES")]
    [InlineData("Kingston-Upon-Thames")]
    public void CanHandle_WithKingstonSlug_ReturnsTrue(string slug)
    {
        // Act
        var result = _sut.CanHandle(slug);

        // Assert
        result.Should().BeTrue();
    }

    [Theory]
    [InlineData("kingston")]
    [InlineData("thames")]
    [InlineData("london")]
    [InlineData("manchester")]
    public void CanHandle_WithNonKingstonSlug_ReturnsFalse(string slug)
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
        result.Should().Contain($"kingston-{month}-{year}.csv");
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
        var month1 = "march";
        var year1 = 2025;
        var month2 = "april";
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
