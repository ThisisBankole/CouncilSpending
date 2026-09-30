using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using OfficeOpenXml;
using CouncilSpending.Application.Interfaces;
using System.Text;

namespace CouncilSpending.Infrastructure.Services;

public class FileParserService : IFileParserService
{
    public FileParserService()
    {
       
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
    }

    public async Task<List<Dictionary<string, string>>> ParseCsvAsync(
        string filePath, 
        CancellationToken cancellationToken = default)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"CSV file not found: {filePath}");
        }

        var rows = new List<Dictionary<string, string>>();

        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var encoding = Encoding.GetEncoding("Windows-1252");

        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            TrimOptions = TrimOptions.Trim,
            MissingFieldFound = null
        };

        using var reader = new StreamReader(filePath, encoding);
        using var csv = new CsvReader(reader, config);

        await csv.ReadAsync();
        csv.ReadHeader();
        
        // Filter out empty headers; normalize whitespace (trim + collapse runs)
        // so headers like " Amount £  (Ex VAT) " match council_schemas mappings
        var headers = csv.HeaderRecord
            .Select((header, index) => new { header = NormalizeHeader(header), index })
            .Where(x => !string.IsNullOrWhiteSpace(x.header))
            .ToList();

        while (await csv.ReadAsync())
        {
            // Council publishers frequently change header casing without changing
            // the meaning of a column (for example, "Payment Date" to
            // "PAYMENT DATE"). Schema mappings should survive those changes.
            var row = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (var headerInfo in headers)
            {
                var value = csv.GetField(headerInfo.index) ?? string.Empty;
                row[headerInfo.header] = value;
            }

            rows.Add(row);
        }

        return rows;
    }

    public async Task<List<Dictionary<string, string>>> ParseXlsxAsync(
    string filePath, 
    CancellationToken cancellationToken = default)
    {
        Console.WriteLine($"[PARSER DEBUG] Starting ParseXlsxAsync for {filePath}");
        Console.WriteLine($"[PARSER DEBUG] Using NEW while loop approach");
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"XLSX file not found: {filePath}");
        }

        var rows = new List<Dictionary<string, string>>();

        using var package = new ExcelPackage(new FileInfo(filePath));
        
        if (package.Workbook.Worksheets.Count == 0)
        {
            throw new InvalidOperationException("Excel file has no worksheets");
        }

        foreach (var worksheet in package.Workbook.Worksheets)
        {
            var colCount = worksheet.Dimension?.Columns ?? 0;

            if (colCount == 0)
            {
                continue; 
            }

            // Read headers
            var headers = new List<string>();
            for (int col = 1; col <= colCount; col++)
            {
                var headerValue = NormalizeHeader(worksheet.Cells[1, col].Text ?? string.Empty);
                headers.Add(headerValue);
            }

            // Check if this sheet has data columns
            var hasDataColumns = headers.Any(h => 
                h.Contains("supplier", StringComparison.OrdinalIgnoreCase) ||
                h.Contains("vendor", StringComparison.OrdinalIgnoreCase) ||
                h.Contains("beneficiary", StringComparison.OrdinalIgnoreCase) ||
                h.Contains("amount", StringComparison.OrdinalIgnoreCase) ||
                h.Contains("date", StringComparison.OrdinalIgnoreCase));

            if (!hasDataColumns)
            {
                continue; 
            }

            // Ignore Dimension completely - read row by row until we find 100 consecutive empty rows
            int row = 2;
            int consecutiveEmptyRows = 0;
            int maxEmptyRows = 100; // Stop after 100 empty rows in a row

            while (consecutiveEmptyRows < maxEmptyRows && row < 1000000) // Safety limit
            {
             
               // Check if entire row is empty
                bool rowIsEmpty = true;
                for (int col = 1; col <= colCount; col++)
                {
                    var cellValue = worksheet.Cells[row, col].Value; // Changed from .Text
                    if (cellValue != null && !string.IsNullOrWhiteSpace(cellValue.ToString()))
                    {
                        rowIsEmpty = false;
                        break;
                    }
                }

                if (rowIsEmpty)
                {
                    consecutiveEmptyRows++;
                    row++;
                    continue;
                }

                // Reset empty counter - found data
                consecutiveEmptyRows = 0;

                // Read this row
                var rowDict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

                for (int col = 1; col <= colCount; col++)
                {
                    var header = headers[col - 1];
                    var cell = worksheet.Cells[row, col];

                    if (cell.Value is DateTime dateValue)
                    {
                        rowDict[header] = dateValue.ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        var cellValue = cell.Text?.Trim() ?? string.Empty;
                        rowDict[header] = cellValue;
                    }
                }

                rows.Add(rowDict);
                row++;
            }

            // Found data in this sheet, stop checking other sheets
            if (rows.Count > 0)
            {
                break;
            }
        }

        return await Task.FromResult(rows);
    }
    public async Task<List<Dictionary<string, string>>> ParseFileAsync(
        string filePath,
        CancellationToken cancellationToken = default)
    {
        var extension = Path.GetExtension(filePath).ToLowerInvariant();

        return extension switch
        {
            ".csv" => await ParseCsvAsync(filePath, cancellationToken),
            ".xlsx" => await ParseXlsxAsync(filePath, cancellationToken),
            ".xls" => throw new NotSupportedException("Old Excel format (.xls) not supported. Please use .xlsx"),
            _ => throw new NotSupportedException($"File format not supported: {extension}")
        };
    }

    private static string NormalizeHeader(string header) =>
        System.Text.RegularExpressions.Regex.Replace(header ?? string.Empty, @"\s+", " ").Trim();
}
