using Microsoft.AspNetCore.Mvc;
using CouncilSpending.Application.Interfaces;
using OfficeOpenXml;

namespace CouncilSpending.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ParserTestController : ControllerBase
{
    private readonly IFileParserService _fileParser;
    private readonly ILogger<ParserTestController> _logger;

    public ParserTestController(
        IFileParserService fileParser,
        ILogger<ParserTestController> logger)
    {
        _fileParser = fileParser;
        _logger = logger;
    }

    [HttpPost("test-xlsx")]
    public async Task<IActionResult> TestXlsxParser()
    {
        try
        {
            // Create a test XLSX file
            var testFilePath = Path.Combine(Path.GetTempPath(), "test-parse.xlsx");
            
            // Create simple Excel file with EPPlus
            using (var package = new OfficeOpenXml.ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Test");
                
                // Headers
                worksheet.Cells[1, 1].Value = "Supplier Name";
                worksheet.Cells[1, 2].Value = "Net Amount";
                worksheet.Cells[1, 3].Value = "Invoice Payment Date";
                
                // Data
                worksheet.Cells[2, 1].Value = "Test Supplier Ltd";
                worksheet.Cells[2, 2].Value = "£1,234.56";
                worksheet.Cells[2, 3].Value = "6-Jun-25";
                
                worksheet.Cells[3, 1].Value = "Another Company";
                worksheet.Cells[3, 2].Value = "£789.00";
                worksheet.Cells[3, 3].Value = "15-Jun-25";
                
                package.SaveAs(new FileInfo(testFilePath));
            }

            _logger.LogInformation("Created test XLSX file: {FilePath}", testFilePath);

            // Parse it
            var rows = await _fileParser.ParseXlsxAsync(testFilePath);

            // Clean up
            System.IO.File.Delete(testFilePath);

            return Ok(new
            {
                success = true,
                message = "XLSX parsed successfully",
                rowCount = rows.Count,
                rows = rows
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "XLSX parser test failed");
            return BadRequest(new
            {
                success = false,
                message = ex.Message
            });
        }
    }

    [HttpPost("test-auto-detect")]
    public async Task<IActionResult> TestAutoDetect([FromQuery] string extension = "xlsx")
    {
        try
        {
            string testFilePath;

            if (extension == "csv")
            {
                // Create CSV
                testFilePath = Path.Combine(Path.GetTempPath(), "test-parse.csv");
                await System.IO.File.WriteAllTextAsync(testFilePath,
                    "Vendor Name,Net,Date of Payment\n" +
                    "Test Vendor,1234.56,01/06/2025\n" +
                    "Another Vendor,789.00,15/06/2025");
            }
            else
            {
                // Create XLSX
                testFilePath = Path.Combine(Path.GetTempPath(), "test-parse.xlsx");
                using var package = new OfficeOpenXml.ExcelPackage();
                var worksheet = package.Workbook.Worksheets.Add("Test");

                worksheet.Cells[1, 1].Value = "Vendor Name";
                worksheet.Cells[1, 2].Value = "Net";
                worksheet.Cells[1, 3].Value = "Date of Payment";

                worksheet.Cells[2, 1].Value = "Test Vendor";
                worksheet.Cells[2, 2].Value = "1234.56";
                worksheet.Cells[2, 3].Value = "01/06/2025";

                package.SaveAs(new FileInfo(testFilePath));
            }

            _logger.LogInformation("Created test file: {FilePath}", testFilePath);

            // Parse with auto-detect
            var rows = await _fileParser.ParseFileAsync(testFilePath);

            // Clean up
            System.IO.File.Delete(testFilePath);

            return Ok(new
            {
                success = true,
                message = $"File parsed successfully (auto-detected {extension})",
                rowCount = rows.Count,
                rows = rows
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Auto-detect test failed");
            return BadRequest(new
            {
                success = false,
                message = ex.Message
            });
        }
    }
    [HttpPost("test-amount-parsing")]
    public IActionResult TestAmountParsing()
    {
        try
        {
            var testCases = new[]
            {
                "£19,785.84",
                "1234.56",
                "£500",
                "$1,234.56",
                "  £1,000.00  ",
                "5880.70",
                "12857.14"
            };

            var results = new List<object>();

            foreach (var testCase in testCases)
            {
                // We'll simulate the parsing logic here
                var cleaned = testCase
                    .Replace("£", "")
                    .Replace("$", "")
                    .Replace("€", "")
                    .Replace(",", "")
                    .Trim();

                decimal.TryParse(cleaned, out decimal amount);

                results.Add(new
                {
                    input = testCase,
                    cleaned = cleaned,
                    parsed = amount
                });
            }

            return Ok(new
            {
                success = true,
                message = "Amount parsing test completed",
                results = results
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Amount parsing test failed");
            return BadRequest(new
            {
                success = false,
                message = ex.Message
            });
        }
    }

    [HttpPost("test-date-parsing")]
    public IActionResult TestDateParsing()
    {
        try
        {
            var testCases = new Dictionary<string, string>
            {
                // Salford format
                { "01/09/2025", "Salford (DD/MM/YYYY)" },
                { "15/09/2025", "Salford variant" },
                
                // Bury format (same as Salford)
                { "28/08/2025", "Bury (DD/MM/YYYY)" },
                
                // Manchester format
                { "6-Jun-25", "Manchester (D-MMM-YY)" },
                { "15-Dec-25", "Manchester variant" },
                
                // Bolton format
                { "23-Jul-25", "Bolton (DD-MMM-YY)" },
                { "01-Apr-25", "Bolton variant" },
                
                // Edge cases
                { "1/9/2025", "Single digit day/month" },
                { "2025-09-01", "ISO format" }
            };

            var results = new List<object>();

            var formats = new[]
            {
                "dd/MM/yyyy",
                "d/M/yyyy",
                "dd-MMM-yy",
                "d-MMM-yy",
                "dd-MMM-yyyy",
                "d-MMM-yyyy",
                "yyyy-MM-dd",
                "dd/MM/yy",
                "d/M/yy"
            };

            foreach (var testCase in testCases)
            {
                DateTime? parsedDate = null;
                string matchedFormat = null;

                // Try each format
                foreach (var format in formats)
                {
                    if (DateTime.TryParseExact(
                        testCase.Key,
                        format,
                        System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None,
                        out DateTime date))
                    {
                        parsedDate = DateTime.SpecifyKind(date, DateTimeKind.Utc);
                        matchedFormat = format;
                        break;
                    }
                }

                // Fallback to general parse
                if (!parsedDate.HasValue && DateTime.TryParse(testCase.Key, out DateTime generalDate))
                {
                    parsedDate = DateTime.SpecifyKind(generalDate, DateTimeKind.Utc);
                    matchedFormat = "General parse";
                }

                results.Add(new
                {
                    input = testCase.Key,
                    description = testCase.Value,
                    parsed = parsedDate?.ToString("yyyy-MM-dd"),
                    matchedFormat = matchedFormat,
                    success = parsedDate.HasValue
                });
            }

            return Ok(new
            {
                success = true,
                message = "Date parsing test completed",
                results = results
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Date parsing test failed");
            return BadRequest(new
            {
                success = false,
                message = ex.Message
            });
        }
    }
}