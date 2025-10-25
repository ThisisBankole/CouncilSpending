using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using OfficeOpenXml;
using CouncilSpending.Application.Interfaces;

namespace CouncilSpending.Infrastructure.Services;

public class FileParserService : IFileParserService
{
    public FileParserService()
    {
        // Required for EPPlus (non-commercial use)
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
    }

    public async Task<List<Dictionary<string, string>>> ParseCsvAsync(
        string filePath, 
        CancellationToken cancellationToken = default)
    {
        // Check if file exists
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"CSV file not found: {filePath}");
        }

        var rows = new List<Dictionary<string, string>>();

        // Configure CSV reader
        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            TrimOptions = TrimOptions.Trim,
            MissingFieldFound = null
        };

        // Open and read CSV file
        using var reader = new StreamReader(filePath);
        using var csv = new CsvReader(reader, config);

        // Read all records as dictionaries
        await csv.ReadAsync();
        csv.ReadHeader();

        while (await csv.ReadAsync())
        {
            var row = new Dictionary<string, string>();
            var headers = csv.HeaderRecord;

            foreach (var header in headers)
            {
                var value = csv.GetField(header) ?? string.Empty;
                row[header] = value;
            }

            rows.Add(row);
        }

        return rows;
    }

    public async Task<List<Dictionary<string, string>>> ParseXlsxAsync(
        string filePath, 
        CancellationToken cancellationToken = default)
    {
        // Check if file exists
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"XLSX file not found: {filePath}");
        }

        var rows = new List<Dictionary<string, string>>();

        // Open Excel file
        using var package = new ExcelPackage(new FileInfo(filePath));
        
        // Get first worksheet
        var worksheet = package.Workbook.Worksheets.FirstOrDefault();
        
        if (worksheet == null)
        {
            throw new InvalidOperationException("Excel file has no worksheets");
        }

        // Get dimensions
        var rowCount = worksheet.Dimension?.Rows ?? 0;
        var colCount = worksheet.Dimension?.Columns ?? 0;

        if (rowCount == 0 || colCount == 0)
        {
            return rows; // Empty worksheet
        }

        // Read headers from first row
        var headers = new List<string>();
        for (int col = 1; col <= colCount; col++)
        {
            var headerValue = worksheet.Cells[1, col].Text?.Trim() ?? string.Empty;
            headers.Add(headerValue);
        }

        // Read data rows (starting from row 2)
        for (int row = 2; row <= rowCount; row++)
        {
            var rowDict = new Dictionary<string, string>();

            for (int col = 1; col <= colCount; col++)
            {
                var header = headers[col - 1];
                var cellValue = worksheet.Cells[row, col].Text?.Trim() ?? string.Empty;
                rowDict[header] = cellValue;
            }

            rows.Add(rowDict);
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
}