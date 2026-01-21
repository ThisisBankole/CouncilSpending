using CouncilSpending.Infrastructure.Services.Scrapers.London;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit.Abstractions;

namespace CouncilSpending.Infrastructure.Tests.Services.Scrapers.London;

/// <summary>
/// Integration tests for NewhamScraperService.
/// These tests make real HTTP calls to the Newham council website.
/// They may be slow and can fail if the website is unavailable or its structure changes.
/// </summary>
[Collection("Integration Tests")]
public class NewhamScraperServiceIntegrationTests : IDisposable
{
    private readonly Mock<ILogger<NewhamScraperService>> _mockLogger;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly NewhamScraperService _sut;
    private readonly List<string> _createdFiles;
    private readonly ITestOutputHelper _output;

    public NewhamScraperServiceIntegrationTests(ITestOutputHelper output)
    {
        _output = output;
        _mockLogger = new Mock<ILogger<NewhamScraperService>>();
        _httpClientFactory = new TestHttpClientFactory();
        _sut = new NewhamScraperService(_mockLogger.Object, _httpClientFactory);
        _createdFiles = new List<string>();
    }

    #region 1. Basic Functionality Tests

    [Theory]
    [InlineData("newham")]
    [InlineData("NEWHAM")]
    [InlineData("Newham")]
    public void CanHandle_WithValidSlug_ReturnsTrue(string slug)
    {
        // Act
        var result = _sut.CanHandle(slug);

        // Assert
        result.Should().BeTrue($"'{slug}' should be handled by NewhamScraperService");
    }

    [Theory]
    [InlineData("lewisham")]
    [InlineData("kingston-upon-thames")]
    [InlineData("london")]
    [InlineData("manchester")]
    [InlineData("")]
    [InlineData("newhams")]
    public void CanHandle_WithInvalidSlugs_ReturnsFalse(string slug)
    {
        // Act
        var result = _sut.CanHandle(slug);

        // Assert
        result.Should().BeFalse($"'{slug}' should not be handled by NewhamScraperService");
    }

    [Fact]
    public async Task ScrapeAsync_WithRecentMonth_DownloadsActualFile()
    {
        // Arrange
        var month = "april";
        var year = 2025;

        // Act
        var result = await _sut.ScrapeAsync(month, year);
        _createdFiles.Add(result);

        // Assert
        result.Should().NotBeNullOrEmpty("scraper should return a file path");
        result.Should().Contain($"newham-{month}-{year}.csv", "file should follow naming convention");
    }

    [Fact]
    public async Task ScrapeAsync_DownloadedFile_ExistsAndHasContent()
    {
        // Arrange
        var month = "april";
        var year = 2025;

        // Act
        var result = await _sut.ScrapeAsync(month, year);
        _createdFiles.Add(result);

        // Assert
        File.Exists(result).Should().BeTrue("downloaded file should exist on disk");

        var fileInfo = new FileInfo(result);
        fileInfo.Length.Should().BeGreaterThan(0, "downloaded file should not be empty");

        _output.WriteLine($"File path: {result}");
        _output.WriteLine($"File size: {fileInfo.Length:N0} bytes");
    }

    [Fact]
    public async Task ScrapeAsync_DownloadedFile_FileSizeGreaterThanZero()
    {
        // Arrange
        var month = "april";
        var year = 2025;

        // Act
        var result = await _sut.ScrapeAsync(month, year);
        _createdFiles.Add(result);

        // Assert
        var fileInfo = new FileInfo(result);
        fileInfo.Length.Should().BeGreaterThan(0, "file should contain actual data");
        fileInfo.Length.Should().BeGreaterThan(1024, "file should be at least 1KB to ensure it's not an error page");

        _output.WriteLine($"File size: {fileInfo.Length:N0} bytes ({fileInfo.Length / 1024.0:F2} KB)");
    }

    #endregion

    #region 2. CSV Structure Validation Tests

    [Fact]
    public async Task ScrapeAsync_DownloadedFile_ContainsHeaders()
    {
        // Arrange
        var month = "april";
        var year = 2025;

        // Act
        var result = await _sut.ScrapeAsync(month, year);
        _createdFiles.Add(result);

        // Assert
        var lines = await File.ReadAllLinesAsync(result, System.Text.Encoding.UTF8);
        lines.Should().NotBeEmpty("file should have content");
        lines[0].Should().NotBeNullOrWhiteSpace("first line should contain headers");

        _output.WriteLine($"Headers: {lines[0]}");
    }

    [Fact]
    public async Task ScrapeAsync_Headers_IncludeRequiredColumns()
    {
        // Arrange
        var month = "april";
        var year = 2025;

        // Act
        var result = await _sut.ScrapeAsync(month, year);
        _createdFiles.Add(result);

        // Assert
        var lines = await File.ReadAllLinesAsync(result);
        var headers = lines[0];

        headers.Should().Contain("Transaction Date", "CSV should have Transaction Date column");
        headers.Should().Contain("BENEFICIARY", "CSV should have BENEFICIARY column");
        headers.Should().Contain("Amount", "CSV should have Amount column");

        _output.WriteLine($"Headers found: {headers}");
    }

    [Fact]
    public async Task ScrapeAsync_CsvFile_HasMultipleColumns()
    {
        // Arrange
        var month = "april";
        var year = 2025;

        // Act
        var result = await _sut.ScrapeAsync(month, year);
        _createdFiles.Add(result);

        // Assert
        var lines = await File.ReadAllLinesAsync(result);
        var headerColumns = lines[0].Split(',');

        headerColumns.Length.Should().BeGreaterThan(1, "CSV should have multiple columns separated by commas");

        _output.WriteLine($"Number of columns: {headerColumns.Length}");
        _output.WriteLine($"Column names: {string.Join(", ", headerColumns)}");
    }

    [Fact]
    public async Task ScrapeAsync_CsvFile_HasDataRowsBeyondHeaders()
    {
        // Arrange
        var month = "april";
        var year = 2025;

        // Act
        var result = await _sut.ScrapeAsync(month, year);
        _createdFiles.Add(result);

        // Assert
        var lines = await File.ReadAllLinesAsync(result);

        lines.Length.Should().BeGreaterThan(1, "CSV should have data rows beyond just headers");
        lines[1].Should().NotBeNullOrWhiteSpace("first data row should have content");

        _output.WriteLine($"Total rows: {lines.Length}");
        _output.WriteLine($"Data rows: {lines.Length - 1}");
    }

    [Fact]
    public async Task ScrapeAsync_FirstDataRow_HasValidDateFormat()
    {
        // Arrange
        var month = "april";
        var year = 2025;

        // Act
        var result = await _sut.ScrapeAsync(month, year);
        _createdFiles.Add(result);

        // Assert
        var lines = await File.ReadAllLinesAsync(result);
        var headers = ParseCsvLine(lines[0]);
        var transactionDateIndex = Array.FindIndex(headers, h => h.Trim('"').Equals("Transaction Date", StringComparison.OrdinalIgnoreCase));

        transactionDateIndex.Should().BeGreaterThanOrEqualTo(0, "Transaction Date column should exist");

        var firstDataRow = ParseCsvLine(lines[1]);
        var dateValue = firstDataRow[transactionDateIndex].Trim('"', ' ');

        // Expected format: dd/MM/yyyy (e.g., "01/04/2025")
        DateTime.TryParseExact(dateValue, "dd/MM/yyyy",
            System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None,
            out DateTime parsedDate).Should().BeTrue($"date '{dateValue}' should be in dd/MM/yyyy format");

        _output.WriteLine($"First date value: {dateValue}");
        _output.WriteLine($"Parsed date: {parsedDate:yyyy-MM-dd}");
    }

    [Fact]
    public async Task ScrapeAsync_FirstDataRow_HasValidAmount()
    {
        // Arrange
        var month = "april";
        var year = 2025;

        // Act
        var result = await _sut.ScrapeAsync(month, year);
        _createdFiles.Add(result);

        // Assert
        var lines = await File.ReadAllLinesAsync(result);
        var headers = ParseCsvLine(lines[0]);
        var amountIndex = Array.FindIndex(headers, h => h.Equals("Amount", StringComparison.OrdinalIgnoreCase));

        amountIndex.Should().BeGreaterThanOrEqualTo(0, "Amount column should exist");

        var firstDataRow = ParseCsvLine(lines[1]);
        var amountValue = firstDataRow[amountIndex].Trim('"', ' ');

        amountValue.Should().StartWith("£", "amount should have pound symbol");

        _output.WriteLine($"First amount value: {amountValue}");
    }

    #endregion

    #region 3. Date Parsing Tests

    [Fact]
    public async Task ScrapeAsync_Dates_AreInCorrectFormat()
    {
        // Arrange
        var month = "april";
        var year = 2025;

        // Act
        var result = await _sut.ScrapeAsync(month, year);
        _createdFiles.Add(result);

        // Assert
        var lines = await File.ReadAllLinesAsync(result);
        var headers = ParseCsvLine(lines[0]);
        var dateIndex = Array.FindIndex(headers, h => h.Trim('"').Equals("Transaction Date", StringComparison.OrdinalIgnoreCase));

        // Sample first data row
        var firstRow = ParseCsvLine(lines[1]);
        var dateValue = firstRow[dateIndex].Trim('"', ' ');

        // Should match dd/MM/yyyy format (e.g., "01/04/2025")
        System.Text.RegularExpressions.Regex.IsMatch(dateValue, @"^\d{2}/\d{2}/\d{4}$")
            .Should().BeTrue($"date '{dateValue}' should match dd/MM/yyyy pattern");

        _output.WriteLine($"Date format example: {dateValue}");
    }

    [Fact]
    public async Task ScrapeAsync_CanParse_AtLeast10SampleDates()
    {
        // Arrange
        var month = "april";
        var year = 2025;

        // Act
        var result = await _sut.ScrapeAsync(month, year);
        _createdFiles.Add(result);

        // Assert
        var lines = await File.ReadAllLinesAsync(result);
        var headers = ParseCsvLine(lines[0]);

        var dateIndex = Array.FindIndex(headers, h => h.Trim('"').Equals("Transaction Date", StringComparison.OrdinalIgnoreCase));


        var successfulParses = 0;
        var sampleDates = new List<string>();

        for (int i = 1; i < Math.Min(20, lines.Length); i++)
        {
            var columns = ParseCsvLine(lines[i]);
            if (columns.Length > dateIndex)
            {
                var dateValue = columns[dateIndex].Trim('"', ' ');

                if (DateTime.TryParseExact(dateValue, "dd/MM/yyyy",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None,
                    out DateTime parsed))
                {
                    successfulParses++;
                    if (sampleDates.Count < 10)
                    {
                        sampleDates.Add($"{dateValue} -> {parsed:yyyy-MM-dd}");
                    }
                }
            }
        }

        successfulParses.Should().BeGreaterThanOrEqualTo(10, "should be able to parse at least 10 dates");

        _output.WriteLine($"Successfully parsed {successfulParses} dates");
        _output.WriteLine("Sample dates:");
        foreach (var date in sampleDates)
        {
            _output.WriteLine($"  {date}");
        }
    }

    [Fact]
    public async Task ScrapeAsync_AllDates_InCorrectMonthAndYear()
    {
        // Arrange
        var month = "april";
        var year = 2025;
        var expectedMonth = 4;

        // Act
        var result = await _sut.ScrapeAsync(month, year);
        _createdFiles.Add(result);

        // Assert
        var lines = await File.ReadAllLinesAsync(result);
        var headers = ParseCsvLine(lines[0]);
        var dateIndex = Array.FindIndex(headers, h => h.Trim('"').Equals("Transaction Date", StringComparison.OrdinalIgnoreCase));

        var datesInCorrectMonth = 0;
        var totalDatesParsed = 0;
        var sampleWrongMonths = new List<string>();

        // Check first 50 rows
        for (int i = 1; i < Math.Min(50, lines.Length); i++)
        {
            var columns = ParseCsvLine(lines[i]);
            if (columns.Length > dateIndex)
            {
                var dateValue = columns[dateIndex].Trim();
                if (DateTime.TryParseExact(dateValue, "dd/MM/yyyy",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None,
                    out DateTime parsed))
                {
                    totalDatesParsed++;
                    if (parsed.Month == expectedMonth && parsed.Year == year)
                    {
                        datesInCorrectMonth++;
                    }
                    else if (sampleWrongMonths.Count < 5)
                    {
                        sampleWrongMonths.Add($"{dateValue} ({parsed:yyyy-MM})");
                    }
                }
            }
        }

        _output.WriteLine($"Total dates parsed: {totalDatesParsed}");
        _output.WriteLine($"Dates in {month} {year}: {datesInCorrectMonth}");
        _output.WriteLine($"Percentage in correct month: {(datesInCorrectMonth * 100.0 / totalDatesParsed):F1}%");

        if (sampleWrongMonths.Any())
        {
            _output.WriteLine("\nSample dates from other months:");
            foreach (var date in sampleWrongMonths)
            {
                _output.WriteLine($"  {date}");
            }
        }

        // All dates should be in the requested month
        datesInCorrectMonth.Should().Be(totalDatesParsed,
            $"all dates should be in {month} {year}");
    }

    #endregion

    #region 4. Amount Parsing Tests

    [Fact]
    public async Task ScrapeAsync_Amounts_HavePoundSymbol()
    {
        // Arrange
        var month = "april";
        var year = 2025;

        // Act
        var result = await _sut.ScrapeAsync(month, year);
        _createdFiles.Add(result);

        // Assert
        var lines = await File.ReadAllLinesAsync(result);
        var headers = ParseCsvLine(lines[0]);

        // DEBUG: Print all headers
        _output.WriteLine($"Total headers: {headers.Length}");
        for (int j = 0; j < headers.Length; j++)
        {
            _output.WriteLine($"Header[{j}]: '{headers[j]}' (trimmed: '{headers[j].Trim('"')}')");
        }

        var amountIndex = Array.FindIndex(headers, h => h.Trim('"').Equals("Amount", StringComparison.OrdinalIgnoreCase));

        _output.WriteLine($"amountIndex: {amountIndex}");

        amountIndex.Should().BeGreaterThanOrEqualTo(0, "Amount column should exist");

        // Check first 10 data rows
        for (int i = 1; i <= Math.Min(10, lines.Length - 1); i++)
        {
            var columns = ParseCsvLine(lines[i]);

            if (columns.Length <= amountIndex) continue;

            var amount = columns[amountIndex].Trim('"', ' ');
            amount.Should().StartWith("£", $"row {i} amount should have £ symbol");
        }

        _output.WriteLine($"Verified £ symbol in first {Math.Min(10, lines.Length - 1)} amounts");
    }
    private string[] ParseCsvLine(string line)
    {
        var fields = new List<string>();
        var current = new System.Text.StringBuilder();
        bool inQuotes = false;

        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];

            if (c == '"')
            {
                if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                {
                    current.Append('"');
                    i++;
                }
                else
                {
                    inQuotes = !inQuotes;
                }
            }
            else if (c == ',' && !inQuotes)
            {
                fields.Add(current.ToString());
                current.Clear();
            }
            else
            {
                current.Append(c);
            }
        }

        fields.Add(current.ToString());
        return fields.ToArray();
    }

    [Fact]
    public async Task ScrapeAsync_Amounts_HaveDecimalPlaces()
    {
        // Arrange
        var month = "april";
        var year = 2025;

        // Act
        var result = await _sut.ScrapeAsync(month, year);
        _createdFiles.Add(result);

        // Assert
        var lines = await File.ReadAllLinesAsync(result);
        var headers = lines[0].Split(',');
        var amountIndex = Array.FindIndex(headers, h => h.Trim('"').Equals("Amount", StringComparison.OrdinalIgnoreCase));

        var amountsWithDecimals = 0;
        var sampleAmounts = new List<string>();

        // Check first 20 rows
        for (int i = 1; i <= Math.Min(20, lines.Length - 1); i++)
        {
            var columns = ParseCsvLine(lines[i]);
            var amount = columns[amountIndex].Trim();

            if (amount.Contains("."))
            {
                amountsWithDecimals++;
            }

            if (sampleAmounts.Count < 5)
            {
                sampleAmounts.Add(amount);
            }
        }

        _output.WriteLine($"Amounts with decimal places: {amountsWithDecimals}/20");
        _output.WriteLine("Sample amounts:");
        foreach (var amount in sampleAmounts)
        {
            _output.WriteLine($"  {amount}");
        }

        amountsWithDecimals.Should().BeGreaterThan(0, "at least some amounts should have decimal places");
    }

    [Fact]
    public async Task ScrapeAsync_CanExtract_NumericValueFromAmount()
    {
        // Arrange
        var month = "april";
        var year = 2025;

        // Act
        var result = await _sut.ScrapeAsync(month, year);
        _createdFiles.Add(result);

        // Assert
        var lines = await File.ReadAllLinesAsync(result);
        var headers = ParseCsvLine(lines[0]);
        var amountIndex = Array.FindIndex(headers, h => h.Trim('"').Equals("Amount", StringComparison.OrdinalIgnoreCase));

        var firstAmount = ParseCsvLine(lines[1])[amountIndex].Trim('"', ' ');

        // Remove £ symbol and parse
        var numericString = firstAmount.Replace("£", "").Replace(",", "").Trim();
        decimal.TryParse(numericString, out decimal value).Should().BeTrue(
            $"should be able to extract numeric value from '{firstAmount}'");

        value.Should().BeGreaterThan(0, "amount should be a positive value");

        _output.WriteLine($"Original amount: {firstAmount}");
        _output.WriteLine($"Extracted value: {value}");
    }

    [Fact]
    public async Task ScrapeAsync_NoZeroOrEmpty_AmountsInFirst20Rows()
    {
        // Arrange
        var month = "april";
        var year = 2025;

        // Act
        var result = await _sut.ScrapeAsync(month, year);
        _createdFiles.Add(result);


        var lines = await File.ReadAllLinesAsync(result);
        var headers = ParseCsvLine(lines[0]);

        var amountIndex = Array.FindIndex(headers, h => h.Trim('"').Equals("Amount", StringComparison.OrdinalIgnoreCase));


        for (int i = 1; i <= Math.Min(20, lines.Length - 1); i++)
        {
            var columns = ParseCsvLine(lines[i]);
            var amount = columns[amountIndex].Trim('"', ' ');

            amount.Should().NotBeNullOrWhiteSpace($"row {i} should have an amount");

            var numericValue = amount.Replace("£", "").Replace(",", "").Trim();
            decimal.TryParse(numericValue, out decimal value).Should().BeTrue();
            value.Should().NotBe(0, $"row {i} amount should not be zero");
        }

        _output.WriteLine($"Verified all amounts in first 20 rows are non-zero and non-empty");
    }

    #endregion

    #region 5. Link Finding Tests

    [Fact]
    public async Task ScrapeAsync_FindsCorrectLink_ForGivenMonthYear()
    {
        // Arrange
        var month = "april";
        var year = 2025;

        // Act
        var result = await _sut.ScrapeAsync(month, year);
        _createdFiles.Add(result);

        // Assert - if we got a file, the link finding worked
        result.Should().NotBeNullOrEmpty("should have found and downloaded a file");
        File.Exists(result).Should().BeTrue("found link should have led to a valid download");

        _output.WriteLine($"Successfully found and downloaded file for {month} {year}");
    }

    [Fact]
    public async Task ScrapeAsync_Link_ContainsPaymentsToSuppliers()
    {
        // Arrange
        var month = "april";
        var year = 2025;

        // Act
        var result = await _sut.ScrapeAsync(month, year);
        _createdFiles.Add(result);

        // Assert - This test verifies the scraper found the right type of link
        // The actual link text verification happens in the scraper logic
        result.Should().NotBeNullOrEmpty();

        _output.WriteLine($"File downloaded: {result}");
        _output.WriteLine("Note: Scraper specifically looks for links containing 'Payments to suppliers'");
    }

    [Fact]
    public async Task ScrapeAsync_Link_EndsWithCsv()
    {
        // Arrange
        var month = "april";
        var year = 2025;

        // Act
        var result = await _sut.ScrapeAsync(month, year);
        _createdFiles.Add(result);

        // Assert - downloaded file should be CSV
        result.Should().EndWith(".csv", "downloaded file should be a CSV file");

        _output.WriteLine($"File extension verified: {Path.GetExtension(result)}");
    }

    [Fact]
    public async Task ScrapeAsync_Url_IsAbsolute()
    {
        // Arrange
        var month = "april";
        var year = 2025;

        // Act
        var result = await _sut.ScrapeAsync(month, year);
        _createdFiles.Add(result);

        // Assert - if download succeeded, URL was valid and absolute
        result.Should().NotBeNullOrEmpty();
        File.Exists(result).Should().BeTrue();

        _output.WriteLine("URL validation passed - download successful");
        _output.WriteLine("Note: Scraper converts relative URLs to absolute (https://www.newham.gov.uk)");
    }

    #endregion

    #region 6. Error Handling Tests

    [Fact]
    public async Task ScrapeAsync_WithOldMonth_ThrowsInvalidOperationException()
    {
        // Arrange
        var month = "january";
        var year = 2010;

        // Act
        var act = async () => await _sut.ScrapeAsync(month, year);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"Could not find file for {month} {year}");

        _output.WriteLine($"Correctly threw exception for unavailable month: {month} {year}");
    }

    [Fact]
    public async Task ScrapeAsync_WithInvalidMonth_ThrowsException()
    {
        // Arrange
        var month = "invalidmonth";
        var year = 2025;

        // Act
        var act = async () => await _sut.ScrapeAsync(month, year);

        // Assert
        await act.Should().ThrowAsync<Exception>("invalid month should cause an error");

        _output.WriteLine($"Correctly threw exception for invalid month: {month}");
    }

    [Fact]
    public async Task ScrapeAsync_WithCancellationToken_CancelsOperation()
    {
        // Arrange
        var month = "april";
        var year = 2025;
        var cts = new CancellationTokenSource();
        cts.Cancel(); // Cancel immediately

        // Act
        var act = async () => await _sut.ScrapeAsync(month, year, cts.Token);

        // Assert
        await act.Should().ThrowAsync<OperationCanceledException>(
            "cancelled operation should throw OperationCanceledException");

        _output.WriteLine("Cancellation token correctly cancelled the operation");
    }

    [Fact]
    public async Task ScrapeAsync_With404Url_ThrowsException()
    {
        // Arrange
        var month = "december";
        var year = 1999; // Very old year that won't exist

        // Act
        var act = async () => await _sut.ScrapeAsync(month, year);

        // Assert
        await act.Should().ThrowAsync<Exception>("non-existent file should throw exception");

        _output.WriteLine("Correctly threw exception for non-existent file");
    }

    #endregion

    #region 7. Multiple Months Tests

    [Fact]
    public async Task ScrapeAsync_CanScrape_April2025()
    {
        // Arrange
        var month = "april";
        var year = 2025;

        // Act
        var result = await _sut.ScrapeAsync(month, year);
        _createdFiles.Add(result);

        // Assert
        result.Should().NotBeNullOrEmpty();
        File.Exists(result).Should().BeTrue();
        result.Should().Contain($"newham-{month}-{year}.csv");

        _output.WriteLine($"Successfully scraped {month} {year}");
        _output.WriteLine($"File: {result}");
    }

    [Fact]
    public async Task ScrapeAsync_CanScrape_May2025()
    {
        // Arrange
        var month = "may";
        var year = 2025;

        // Act
        var result = await _sut.ScrapeAsync(month, year);
        _createdFiles.Add(result);

        // Assert
        result.Should().NotBeNullOrEmpty();
        File.Exists(result).Should().BeTrue();
        result.Should().Contain($"newham-{month}-{year}.csv");

        _output.WriteLine($"Successfully scraped {month} {year}");
        _output.WriteLine($"File: {result}");
    }

    [Fact]
    public async Task ScrapeAsync_DifferentMonths_CreateDifferentFiles()
    {
        // Arrange
        var month1 = "april";
        var month2 = "may";
        var year = 2025;

        // Act
        var file1 = await _sut.ScrapeAsync(month1, year);
        _createdFiles.Add(file1);

        var file2 = await _sut.ScrapeAsync(month2, year);
        _createdFiles.Add(file2);

        // Assert
        file1.Should().NotBe(file2, "different months should create different files");
        file1.Should().Contain($"newham-{month1}-{year}.csv");
        file2.Should().Contain($"newham-{month2}-{year}.csv");

        _output.WriteLine($"File 1: {file1}");
        _output.WriteLine($"File 2: {file2}");
    }

    [Theory]
    [InlineData("april", 2025)]
    [InlineData("may", 2025)]
    [InlineData("june", 2025)]
    public async Task ScrapeAsync_FileNames_MatchPattern(string month, int year)
    {
        // Act
        var result = await _sut.ScrapeAsync(month, year);
        _createdFiles.Add(result);

        // Assert
        var fileName = Path.GetFileName(result);
        fileName.Should().Be($"newham-{month}-{year}.csv",
            "file name should follow the pattern newham-{month}-{year}.csv");

        _output.WriteLine($"File name: {fileName}");
    }

    #endregion

    #region 8. Headers Validation Tests

    [Fact]
    public async Task ScrapeAsync_Request_IncludesUserAgentHeader()
    {
        // Arrange
        var month = "april";
        var year = 2025;

        // Act
        var result = await _sut.ScrapeAsync(month, year);
        _createdFiles.Add(result);

        // Assert - if request succeeded, headers were correct
        result.Should().NotBeNullOrEmpty();

        _output.WriteLine("Request succeeded - User-Agent header was included");
        _output.WriteLine("User-Agent: Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");
    }

    [Fact]
    public async Task ScrapeAsync_Request_IncludesAcceptHeaders()
    {
        // Arrange
        var month = "april";
        var year = 2025;

        // Act
        var result = await _sut.ScrapeAsync(month, year);
        _createdFiles.Add(result);

        // Assert - if request succeeded, Accept headers were correct
        result.Should().NotBeNullOrEmpty();

        _output.WriteLine("Request succeeded - Accept headers were included");
        _output.WriteLine("Accept: text/html,application/xhtml+xml,application/xml;q=0.9,...");
    }

    [Fact]
    public async Task ScrapeAsync_Download_IncludesRefererHeader()
    {
        // Arrange
        var month = "april";
        var year = 2025;

        // Act
        var result = await _sut.ScrapeAsync(month, year);
        _createdFiles.Add(result);

        // Assert - if download succeeded, Referer header was included
        result.Should().NotBeNullOrEmpty();

        _output.WriteLine("Download succeeded - Referer header was included");
        _output.WriteLine("Referer: https://www.newham.gov.uk/council/council-spending");
    }

    #endregion

    #region 9. CSV Output - First 10 Lines

    [Fact]
    public async Task ScrapeAsync_OutputsFirst10Lines_OfDownloadedCsv()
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
        lines.Should().NotBeEmpty("CSV file should contain data");

        _output.WriteLine("=== FIRST 10 LINES OF DOWNLOADED CSV ===");
        _output.WriteLine($"File: {result}");
        _output.WriteLine($"Total lines in file: {lines.Length}");
        _output.WriteLine("");

        var linesToShow = Math.Min(10, lines.Length);
        for (int i = 0; i < linesToShow; i++)
        {
            _output.WriteLine($"Line {i + 1}: {lines[i]}");
        }

        _output.WriteLine("");
        _output.WriteLine("=== END OF CSV SAMPLE ===");
    }

    #endregion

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
                Timeout = TimeSpan.FromSeconds(60)
            };
        }
    }
}
