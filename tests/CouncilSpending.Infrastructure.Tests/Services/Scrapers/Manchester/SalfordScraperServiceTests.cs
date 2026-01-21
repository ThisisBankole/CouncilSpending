using CouncilSpending.Infrastructure.Services.Scrapers.Manchester;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Moq.Protected;
using System.Net;

namespace CouncilSpending.Infrastructure.Tests.Services.Scrapers.Manchester;

public class SalfordScraperServiceTests
{
    private readonly Mock<ILogger<SalfordScraperService>> _mockLogger;
    private readonly Mock<IHttpClientFactory> _mockHttpClientFactory;
    private readonly Mock<HttpMessageHandler> _mockHttpMessageHandler;
    private readonly SalfordScraperService _sut;

    public SalfordScraperServiceTests()
    {
        _mockLogger = new Mock<ILogger<SalfordScraperService>>();
        _mockHttpClientFactory = new Mock<IHttpClientFactory>();
        _mockHttpMessageHandler = new Mock<HttpMessageHandler>();

        var httpClient = new HttpClient(_mockHttpMessageHandler.Object);
        _mockHttpClientFactory
            .Setup(x => x.CreateClient(It.IsAny<string>()))
            .Returns(httpClient);

        _sut = new SalfordScraperService(
            _mockLogger.Object,
            _mockHttpClientFactory.Object);
    }

    [Theory]
    [InlineData("salford")]
    [InlineData("SALFORD")]
    [InlineData("Salford")]
    public void CanHandle_WithSalfordSlug_ReturnsTrue(string slug)
    {
        // Act
        var result = _sut.CanHandle(slug);

        // Assert
        result.Should().BeTrue();
    }

    [Theory]
    [InlineData("manchester")]
    [InlineData("trafford")]
    [InlineData("wigan")]
    public void CanHandle_WithNonSalfordSlug_ReturnsFalse(string slug)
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
        var expectedBaseUrl = "https://www.salford.gov.uk/your-council/finance/council-expenditure-over-500/";
        var downloadUrl = $"https://www.salford.gov.uk/media/12345/april-2024.csv";

        // Mock the page HTML response
        var htmlContent = CreateMockHtmlWithCsvLink(month, year, downloadUrl);

        var sequence = new Queue<HttpResponseMessage>();
        sequence.Enqueue(new HttpResponseMessage
        {
            StatusCode = HttpStatusCode.OK,
            Content = new StringContent(htmlContent)
        });
        sequence.Enqueue(new HttpResponseMessage
        {
            StatusCode = HttpStatusCode.OK,
            Content = new StringContent("Date,Supplier,Amount\n2024-04-15,Test Supplier,1000")
        });

        _mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(() => sequence.Dequeue());

        // Act
        var result = await _sut.ScrapeAsync(month, year);

        // Assert
        result.Should().NotBeNullOrEmpty();
        result.Should().Contain($"salford-{month}-{year}.csv");
        File.Exists(result).Should().BeTrue();

        // Cleanup
        if (File.Exists(result))
            File.Delete(result);
    }

    [Fact]
    public async Task ScrapeAsync_WhenNoMatchingLinkFound_ThrowsInvalidOperationException()
    {
        // Arrange
        var month = "april";
        var year = 2024;

        // HTML without matching link
        var htmlContent = "<html><body><a href='/other.csv'>Other File</a></body></html>";

        _mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(htmlContent)
            });

        // Act
        var act = async () => await _sut.ScrapeAsync(month, year);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"Could not find download link for {month} {year}");
    }

    [Theory]
    [InlineData("january", 2024)]
    [InlineData("february", 2024)]
    [InlineData("march", 2024)]
    public async Task ScrapeAsync_WithDifferentMonths_FindsCorrectLink(string month, int year)
    {
        // Arrange
        var downloadUrl = $"https://www.salford.gov.uk/media/12345/{month}-{year}.csv";
        var htmlContent = CreateMockHtmlWithCsvLink(month, year, downloadUrl);

        var sequence = new Queue<HttpResponseMessage>();
        sequence.Enqueue(new HttpResponseMessage
        {
            StatusCode = HttpStatusCode.OK,
            Content = new StringContent(htmlContent)
        });
        sequence.Enqueue(new HttpResponseMessage
        {
            StatusCode = HttpStatusCode.OK,
            Content = new StringContent($"Date,Supplier,Amount\n{year}-{GetMonthNumber(month)}-15,Test,1000")
        });

        _mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(() => sequence.Dequeue());

        // Act
        var result = await _sut.ScrapeAsync(month, year);

        // Assert
        result.Should().Contain($"salford-{month}-{year}.csv");

        // Cleanup
        if (File.Exists(result))
            File.Delete(result);
    }

    [Fact]
    public async Task ScrapeAsync_WhenDownloadedFileIsPdf_ThrowsInvalidOperationException()
    {
        // Arrange
        var month = "april";
        var year = 2024;
        var downloadUrl = $"https://www.salford.gov.uk/media/12345/{month}-{year}.csv";
        var htmlContent = CreateMockHtmlWithCsvLink(month, year, downloadUrl);

        var sequence = new Queue<HttpResponseMessage>();
        sequence.Enqueue(new HttpResponseMessage
        {
            StatusCode = HttpStatusCode.OK,
            Content = new StringContent(htmlContent)
        });
        sequence.Enqueue(new HttpResponseMessage
        {
            StatusCode = HttpStatusCode.OK,
            Content = new ByteArrayContent(new byte[] { 0x25, 0x50, 0x44, 0x46 }) // PDF header
            {
                Headers = { ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/pdf") }
            }
        });

        _mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(() => sequence.Dequeue());

        // Act
        var act = async () => await _sut.ScrapeAsync(month, year);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*PDF*");
    }

    [Fact]
    public async Task ScrapeAsync_WhenBasePageRequestFails_ThrowsException()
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
                StatusCode = HttpStatusCode.InternalServerError
            });

        // Act
        var act = async () => await _sut.ScrapeAsync(month, year);

        // Assert
        await act.Should().ThrowAsync<HttpRequestException>();
    }

    [Fact]
    public async Task ScrapeAsync_WithRelativeUrl_ConvertsToAbsoluteUrl()
    {
        // Arrange
        var month = "april";
        var year = 2024;
        var relativeUrl = $"/media/12345/{month}-{year}.csv";
        var htmlContent = CreateMockHtmlWithCsvLink(month, year, relativeUrl);

        var capturedRequests = new List<HttpRequestMessage>();

        _mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .Callback<HttpRequestMessage, CancellationToken>((req, _) => capturedRequests.Add(req))
            .ReturnsAsync(() =>
            {
                if (capturedRequests.Count == 1)
                {
                    return new HttpResponseMessage
                    {
                        StatusCode = HttpStatusCode.OK,
                        Content = new StringContent(htmlContent)
                    };
                }
                return new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent("Date,Supplier,Amount\n2024-04-15,Test,1000")
                };
            });

        // Act
        var result = await _sut.ScrapeAsync(month, year);

        // Assert
        capturedRequests.Should().HaveCount(2);
        capturedRequests[1].RequestUri.Should().NotBeNull();
        capturedRequests[1].RequestUri!.ToString().Should().StartWith("https://www.salford.gov.uk");

        // Cleanup
        if (File.Exists(result))
            File.Delete(result);
    }

    private string CreateMockHtmlWithCsvLink(string month, int year, string url)
    {
        return $@"
            <html>
            <body>
                <a href='{url}'>Council Expenditure {month} {year} CSV Report</a>
            </body>
            </html>";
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
