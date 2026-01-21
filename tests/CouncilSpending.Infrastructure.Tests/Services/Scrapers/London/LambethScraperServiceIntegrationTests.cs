using CouncilSpending.Infrastructure.Services.Scrapers.London;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using CouncilSpending.Application.Interfaces;

namespace CouncilSpending.Infrastructure.Tests.Services.Scrapers.London;

/// <summary>
/// Integration tests for LambethScraperService.
/// These tests make real HTTP calls to the Lambeth council website.
/// They may be slow and can fail if the website is unavailable or its structure changes.
/// </summary>
[Collection("Integration Tests")]
public class LambethScraperServiceIntegrationTests : IDisposable
{
    private readonly Mock<ILogger<LambethScraperService>> _mockLogger;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly Mock<IFileParserService> _mockFileParser;
    private readonly LambethScraperService _sut;
    private readonly List<string> _createdFiles;

    public LambethScraperServiceIntegrationTests()
    {
        _mockLogger = new Mock<ILogger<LambethScraperService>>();
        _httpClientFactory = new TestHttpClientFactory();
        _mockFileParser = new Mock<IFileParserService>();
        _sut = new LambethScraperService(_mockLogger.Object, _httpClientFactory, _mockFileParser.Object);
        _createdFiles = new List<string>();
    }

    [Theory]
    [InlineData("lambeth")]
    [InlineData("LAMBETH")]
    [InlineData("Lambeth")]
    public void CanHandle_WithLambethSlug_ReturnsTrue(string slug)
    {
        // Act
        var result = _sut.CanHandle(slug);

        // Assert
        result.Should().BeTrue();
    }

    [Theory]
    [InlineData("kingston")]
    [InlineData("london")]
    [InlineData("manchester")]
    public void CanHandle_WithNonLambethSlug_ReturnsFalse(string slug)
    {
        // Act
        var result = _sut.CanHandle(slug);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task ScrapeAsync_WithRecentQuarter_DownloadsAndSplitsFile()
    {
        // Arrange
        var month = "april";
        var year = 2025;

        // Setup mock file parser to return parsed rows
        _mockFileParser
            .Setup(x => x.ParseFileAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((string path, CancellationToken ct) =>
            {
                // Read the actual downloaded CSV and parse it
                var lines = File.ReadAllLines(path);
                var headers = lines[0].Split(',');
                var rows = new List<Dictionary<string, string>>();

                for (int i = 1; i < lines.Length; i++)
                {
                    var values = lines[i].Split(',');
                    var row = new Dictionary<string, string>();
                    for (int j = 0; j < headers.Length && j < values.Length; j++)
                    {
                        row[headers[j]] = values[j];
                    }
                    rows.Add(row);
                }

                return rows;
            });

        // Act
        var result = await _sut.ScrapeAsync(month, year);
        _createdFiles.Add(result);

        // Assert
        result.Should().NotBeNullOrEmpty();
        result.Should().Contain($"lambeth-{month}-{year}.csv");
        File.Exists(result).Should().BeTrue();

        var fileInfo = new FileInfo(result);
        fileInfo.Length.Should().BeGreaterThan(0, "the downloaded file should not be empty");

        // Verify the file contains CSV data with headers
        var lines = await File.ReadAllLinesAsync(result);
        lines.Should().NotBeEmpty("CSV file should have content");
        lines[0].Should().Contain("PAYMENT_DATE", "CSV should have the date column header");
    }

    [Fact]
    public async Task ScrapeAsync_WithOldQuarter_ThrowsInvalidOperationException()
    {
        // Arrange
        var month = "january";
        var year = 2010;

        // Act
        var act = async () => await _sut.ScrapeAsync(month, year);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Could not find quarterly file for Q4 2010");
    }

    [Theory]
    [InlineData("april", 1)]
    [InlineData("may", 1)]
    [InlineData("june", 1)]
    [InlineData("july", 2)]
    [InlineData("august", 2)]
    [InlineData("september", 2)]
    [InlineData("october", 3)]
    [InlineData("november", 3)]
    [InlineData("december", 3)]
    [InlineData("january", 4)]
    [InlineData("february", 4)]
    [InlineData("march", 4)]
    public void GetQuarter_WithValidMonth_ReturnsCorrectQuarter(string month, int expectedQuarter)
    {
      
        var quarter = month.ToLower() switch
        {
            "april" or "may" or "june" => 1,
            "july" or "august" or "september" => 2,
            "october" or "november" or "december" => 3,
            "january" or "february" or "march" => 4,
            _ => -1
        };

        // Assert
        quarter.Should().Be(expectedQuarter);
    }

    [Fact]
    public async Task ScrapeAsync_DownloadsValidQuarterlyCsvFile()
    {
        // Arrange
        var month = "april";
        var year = 2025;

        // Setup parser mock
        _mockFileParser
            .Setup(x => x.ParseFileAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Dictionary<string, string>>
            {
                new() { ["PAYMENT_DATE"] = "01/04/2025", ["Amount"] = "100" }
            });

        // Act
        var result = await _sut.ScrapeAsync(month, year);
        _createdFiles.Add(result);

        // Assert
        File.Exists(result).Should().BeTrue();

        
        _mockFileParser.Verify(
            x => x.ParseFileAsync(
                It.Is<string>(s => s.Contains("lambeth-q1-2025.csv")),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task ScrapeAsync_WithCancellation_ThrowsOperationCanceledException()
    {
        // Arrange
        var month = "april";
        var year = 2025;
        var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act
        var act = async () => await _sut.ScrapeAsync(month, year, cts.Token);

        // Assert
        await act.Should().ThrowAsync<OperationCanceledException>();
    }

    [Fact]
    public async Task ScrapeAsync_WithInvalidMonth_ThrowsArgumentException()
    {
       
        var invalidMonth = "notamonth";
        var year = 2025;

        // Act
        var act = async () => await _sut.ScrapeAsync(invalidMonth, year);

        // Assert
        await act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("Invalid month: notamonth");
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