using CouncilSpending.Application.Interfaces;
using CouncilSpending.Infrastructure.Services.Scrapers.Manchester;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Moq.Protected;
using System.Net;

namespace CouncilSpending.Infrastructure.Tests.Services.Scrapers.Manchester;

public class TraffordScraperServiceTests
{
    private readonly Mock<ILogger<TraffordScraperService>> _mockLogger;
    private readonly Mock<IHttpClientFactory> _mockHttpClientFactory;
    private readonly Mock<IFileParserService> _mockFileParser;
    private readonly Mock<HttpMessageHandler> _mockHttpMessageHandler;
    private readonly TraffordScraperService _sut;

    public TraffordScraperServiceTests()
    {
        _mockLogger = new Mock<ILogger<TraffordScraperService>>();
        _mockHttpClientFactory = new Mock<IHttpClientFactory>();
        _mockFileParser = new Mock<IFileParserService>();
        _mockHttpMessageHandler = new Mock<HttpMessageHandler>();

        var httpClient = new HttpClient(_mockHttpMessageHandler.Object);
        _mockHttpClientFactory
            .Setup(x => x.CreateClient(It.IsAny<string>()))
            .Returns(httpClient);

        _sut = new TraffordScraperService(
            _mockLogger.Object,
            _mockHttpClientFactory.Object,
            _mockFileParser.Object);
    }

    [Theory]
    [InlineData("trafford")]
    [InlineData("TRAFFORD")]
    [InlineData("Trafford")]
    public void CanHandle_WithTraffordSlug_ReturnsTrue(string slug)
    {
        // Act
        var result = _sut.CanHandle(slug);

        // Assert
        result.Should().BeTrue();
    }

    [Theory]
    [InlineData("manchester")]
    [InlineData("salford")]
    [InlineData("wigan")]
    public void CanHandle_WithNonTraffordSlug_ReturnsFalse(string slug)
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
        var expectedUrl = "https://legacy.trafford.gov.uk/about-your-council/open-data/docs/trafford-supplier-spend-2024-25.zip";

        // Create a mock ZIP file content
        var zipBytes = CreateMockZipFile();

        _mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req => req.RequestUri!.ToString() == expectedUrl),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new ByteArrayContent(zipBytes)
            });

        // Mock the file parser to return sample data
        var mockData = new List<Dictionary<string, string>>
        {
            new() { { "PaymentDate", "2024-04-15" }, { "Supplier", "Test Supplier" }, { "Amount", "1000" } },
            new() { { "PaymentDate", "2024-04-20" }, { "Supplier", "Another Supplier" }, { "Amount", "2000" } }
        };

        _mockFileParser
            .Setup(x => x.ParseFileAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockData);

        // Act
        var result = await _sut.ScrapeAsync(month, year);

        // Assert
        result.Should().NotBeNullOrEmpty();
        result.Should().Contain($"trafford-{month}-{year}.csv");
        File.Exists(result).Should().BeTrue();

        // Cleanup
        if (File.Exists(result))
            File.Delete(result);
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

    [Fact]
    public async Task ScrapeAsync_WhenNoTransactionsForRequestedMonth_ThrowsInvalidOperationException()
    {
        // Arrange
        var month = "april";
        var year = 2024;
        var expectedUrl = "https://legacy.trafford.gov.uk/about-your-council/open-data/docs/trafford-supplier-spend-2024-25.zip";

        var zipBytes = CreateMockZipFile();

        _mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req => req.RequestUri!.ToString() == expectedUrl),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new ByteArrayContent(zipBytes)
            });

        // Mock data with different month
        var mockData = new List<Dictionary<string, string>>
        {
            new() { { "PaymentDate", "2024-05-15" }, { "Supplier", "Test Supplier" }, { "Amount", "1000" } }
        };

        _mockFileParser
            .Setup(x => x.ParseFileAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockData);

        // Act
        var act = async () => await _sut.ScrapeAsync(month, year);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"No transactions found for {month} {year}");
    }

    [Theory]
    [InlineData("april", 2024, "2024-25")]
    [InlineData("march", 2024, "2023-24")]
    [InlineData("january", 2024, "2023-24")]
    [InlineData("december", 2024, "2024-25")]
    public async Task ScrapeAsync_BuildsCorrectFinancialYearUrl(string month, int year, string expectedFyString)
    {
        // Arrange
        var expectedUrl = $"https://legacy.trafford.gov.uk/about-your-council/open-data/docs/trafford-supplier-spend-{expectedFyString}.zip";
        var zipBytes = CreateMockZipFile();

        HttpRequestMessage? capturedRequest = null;

        _mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .Callback<HttpRequestMessage, CancellationToken>((req, _) => capturedRequest = req)
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new ByteArrayContent(zipBytes)
            });

        var mockData = new List<Dictionary<string, string>>
        {
            new() { { "PaymentDate", $"{year}-{month switch { "january" => "01", "march" => "03", "april" => "04", "december" => "12", _ => "01" }}-15" }, { "Supplier", "Test" }, { "Amount", "100" } }
        };

        _mockFileParser
            .Setup(x => x.ParseFileAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockData);

        // Act
        var result = await _sut.ScrapeAsync(month, year);

        // Assert
        capturedRequest.Should().NotBeNull();
        capturedRequest!.RequestUri.Should().NotBeNull();
        capturedRequest.RequestUri!.ToString().Should().Be(expectedUrl);

        // Cleanup
        if (File.Exists(result))
            File.Delete(result);
    }

    [Fact]
    public async Task ScrapeAsync_WhenHttpRequestFails_ThrowsException()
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
        await act.Should().ThrowAsync<HttpRequestException>();
    }

    private byte[] CreateMockZipFile()
    {
        // Create a temporary directory for the CSV
        var tempDir = Path.Combine(Path.GetTempPath(), $"test-zip-{Guid.NewGuid()}");
        Directory.CreateDirectory(tempDir);

        // Create a temporary CSV file in that directory
        var tempCsvPath = Path.Combine(tempDir, "data.csv");
        File.WriteAllText(tempCsvPath, "PaymentDate,Supplier,Amount\n2024-04-15,Test,1000");

        // Create a ZIP file containing the CSV
        var tempZipPath = Path.Combine(Path.GetTempPath(), $"test-{Guid.NewGuid()}.zip");
        System.IO.Compression.ZipFile.CreateFromDirectory(
            tempDir,
            tempZipPath,
            System.IO.Compression.CompressionLevel.Fastest,
            false);

        var zipBytes = File.ReadAllBytes(tempZipPath);

        // Cleanup temp files
        Directory.Delete(tempDir, true);
        File.Delete(tempZipPath);

        return zipBytes;
    }
}
