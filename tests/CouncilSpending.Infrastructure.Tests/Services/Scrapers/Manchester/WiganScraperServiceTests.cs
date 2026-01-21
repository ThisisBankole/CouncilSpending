using CouncilSpending.Application.Interfaces;
using CouncilSpending.Infrastructure.Services.Scrapers.Manchester;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Moq.Protected;
using System.Net;

namespace CouncilSpending.Infrastructure.Tests.Services.Scrapers.Manchester;

public class WiganScraperServiceTests
{
    private readonly Mock<ILogger<WiganScraperService>> _mockLogger;
    private readonly Mock<IHttpClientFactory> _mockHttpClientFactory;
    private readonly Mock<IFileParserService> _mockFileParser;
    private readonly Mock<HttpMessageHandler> _mockHttpMessageHandler;
    private readonly WiganScraperService _sut;

    public WiganScraperServiceTests()
    {
        _mockLogger = new Mock<ILogger<WiganScraperService>>();
        _mockHttpClientFactory = new Mock<IHttpClientFactory>();
        _mockFileParser = new Mock<IFileParserService>();
        _mockHttpMessageHandler = new Mock<HttpMessageHandler>();

        var httpClient = new HttpClient(_mockHttpMessageHandler.Object);
        _mockHttpClientFactory
            .Setup(x => x.CreateClient(It.IsAny<string>()))
            .Returns(httpClient);

        _sut = new WiganScraperService(
            _mockLogger.Object,
            _mockHttpClientFactory.Object,
            _mockFileParser.Object);
    }

    [Theory]
    [InlineData("wigan")]
    [InlineData("WIGAN")]
    [InlineData("Wigan")]
    public void CanHandle_WithWiganSlug_ReturnsTrue(string slug)
    {
        // Act
        var result = _sut.CanHandle(slug);

        // Assert
        result.Should().BeTrue();
    }

    [Theory]
    [InlineData("manchester")]
    [InlineData("salford")]
    [InlineData("trafford")]
    public void CanHandle_WithNonWiganSlug_ReturnsFalse(string slug)
    {
        // Act
        var result = _sut.CanHandle(slug);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task ScrapeAsync_WithValidMonthAndYear_ReturnsFilePath()
    {
        // Arrange
        var month = "april";
        var year = 2024;

        // Setup mock to return success on first URL attempt
        _mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent("Date,Supplier,Amount\n15/04/2024,Test Supplier,1000")
            });

        // Mock the file parser to return sample data
        var mockData = new List<Dictionary<string, string>>
        {
            new() { { "Date", "15/04/2024" }, { "Supplier", "Test Supplier" }, { "Amount", "1000" } },
            new() { { "Date", "20/04/2024" }, { "Supplier", "Another Supplier" }, { "Amount", "2000" } }
        };

        _mockFileParser
            .Setup(x => x.ParseFileAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockData);

        // Act
        var result = await _sut.ScrapeAsync(month, year);

        // Assert
        result.Should().NotBeNullOrEmpty();
        result.Should().Contain($"wigan-{month}-{year}.csv");
        File.Exists(result).Should().BeTrue();

        // Cleanup
        if (File.Exists(result))
            File.Delete(result);
    }

    [Fact]
    public async Task ScrapeAsync_WhenCurrentMonthNotFound_TriesOlderMonths()
    {
        // Arrange
        var month = "april";
        var year = 2024;
        var callCount = 0;

        _mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(() =>
            {
                callCount++;
                // Fail first few attempts, succeed on later one
                if (callCount < 10)
                {
                    return new HttpResponseMessage
                    {
                        StatusCode = HttpStatusCode.NotFound
                    };
                }
                return new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent("Date,Supplier,Amount\n15/04/2024,Test,1000")
                };
            });

        var mockData = new List<Dictionary<string, string>>
        {
            new() { { "Date", "15/04/2024" }, { "Supplier", "Test" }, { "Amount", "1000" } }
        };

        _mockFileParser
            .Setup(x => x.ParseFileAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockData);

        // Act
        var result = await _sut.ScrapeAsync(month, year);

        // Assert
        result.Should().NotBeNullOrEmpty();
        callCount.Should().BeGreaterThan(1);

        // Cleanup
        if (File.Exists(result))
            File.Delete(result);
    }

    [Fact]
    public async Task ScrapeAsync_WhenNoFileFoundAfterRetries_ThrowsInvalidOperationException()
    {
        // Arrange
        var month = "april";
        var year = 2024;

        _mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.NotFound
            });

        // Act
        var act = async () => await _sut.ScrapeAsync(month, year);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*Could not find any Wigan data file*");
    }

    [Fact]
    public async Task ScrapeAsync_WhenNoTransactionsForRequestedMonth_ThrowsInvalidOperationException()
    {
        // Arrange
        var month = "april";
        var year = 2024;

        _mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent("Date,Supplier,Amount\n15/05/2024,Test,1000")
            });

        // Mock data with different month (May instead of April)
        var mockData = new List<Dictionary<string, string>>
        {
            new() { { "Date", "15/05/2024" }, { "Supplier", "Test" }, { "Amount", "1000" } }
        };

        _mockFileParser
            .Setup(x => x.ParseFileAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockData);

        // Act
        var act = async () => await _sut.ScrapeAsync(month, year);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"No transactions found for {month} {year}*");
    }

    [Fact]
    public async Task ScrapeAsync_WithInvalidMonth_ThrowsArgumentException()
    {
        // Arrange
        var invalidMonth = "notamonth";
        var year = 2024;

        // Act
        var act = async () => await _sut.ScrapeAsync(invalidMonth, year);

        // Assert
        await act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("*Invalid month*");
    }

    [Theory]
    [InlineData("january", 2024)]
    [InlineData("march", 2024)]
    [InlineData("december", 2024)]
    public async Task ScrapeAsync_WithDifferentMonths_ParsesCorrectly(string month, int year)
    {
        // Arrange
        var monthNum = GetMonthNumber(month);
        var dateString = $"15/{monthNum}/{year}";

        _mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent($"Date,Supplier,Amount\n{dateString},Test,1000")
            });

        var mockData = new List<Dictionary<string, string>>
        {
            new() { { "Date", dateString }, { "Supplier", "Test" }, { "Amount", "1000" } }
        };

        _mockFileParser
            .Setup(x => x.ParseFileAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockData);

        // Act
        var result = await _sut.ScrapeAsync(month, year);

        // Assert
        result.Should().Contain($"wigan-{month}-{year}.csv");

        // Cleanup
        if (File.Exists(result))
            File.Delete(result);
    }

    [Fact]
    public async Task ScrapeAsync_SkipsRowsWithEmptyDates()
    {
        // Arrange
        var month = "april";
        var year = 2024;

        _mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent("Date,Supplier,Amount\n15/04/2024,Test,1000")
            });

        // Include rows with empty dates
        var mockData = new List<Dictionary<string, string>>
        {
            new() { { "Date", "" }, { "Supplier", "No Date" }, { "Amount", "500" } },
            new() { { "Date", "15/04/2024" }, { "Supplier", "Test" }, { "Amount", "1000" } },
            new() { { "Date", "   " }, { "Supplier", "Whitespace" }, { "Amount", "250" } }
        };

        _mockFileParser
            .Setup(x => x.ParseFileAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockData);

        // Act
        var result = await _sut.ScrapeAsync(month, year);

        // Assert
        result.Should().NotBeNullOrEmpty();

        // Verify the logger was called for empty dates
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Warning,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("empty Date")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.AtLeastOnce);

        // Cleanup
        if (File.Exists(result))
            File.Delete(result);
    }

    [Fact]
    public async Task ScrapeAsync_LogsFailedDateParsing()
    {
        // Arrange
        var month = "april";
        var year = 2024;

        _mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent("Date,Supplier,Amount\n15/04/2024,Test,1000")
            });

        var mockData = new List<Dictionary<string, string>>
        {
            new() { { "Date", "invalid-date" }, { "Supplier", "Bad Date" }, { "Amount", "500" } },
            new() { { "Date", "15/04/2024" }, { "Supplier", "Test" }, { "Amount", "1000" } }
        };

        _mockFileParser
            .Setup(x => x.ParseFileAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockData);

        // Act
        var result = await _sut.ScrapeAsync(month, year);

        // Assert
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Warning,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Failed to parse date")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.AtLeastOnce);

        // Cleanup
        if (File.Exists(result))
            File.Delete(result);
    }

    private string GetMonthNumber(string month)
    {
        return month.ToLower() switch
        {
            "january" => "01",
            "february" => "02",
            "march" => "03",
            "april" => "04",
            "may" => "05",
            "june" => "06",
            "july" => "07",
            "august" => "08",
            "september" => "09",
            "october" => "10",
            "november" => "11",
            "december" => "12",
            _ => "01"
        };
    }
}
