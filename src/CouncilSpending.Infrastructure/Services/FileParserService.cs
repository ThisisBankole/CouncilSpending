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
        
        // Filter out empty headers
        var headers = csv.HeaderRecord
            .Select((header, index) => new { header, index })
            .Where(x => !string.IsNullOrWhiteSpace(x.header))
            .ToList();

        while (await csv.ReadAsync())
        {
            var row = new Dictionary<string, string>();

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
            var rowCount = worksheet.Dimension?.Rows ?? 0;
            var colCount = worksheet.Dimension?.Columns ?? 0;

            if (rowCount < 2 || colCount == 0)
            {
                continue; 
            }

          
            var headers = new List<string>();
            for (int col = 1; col <= colCount; col++)
            {
                var headerValue = worksheet.Cells[1, col].Text?.Trim() ?? string.Empty;
                headers.Add(headerValue);
            }

            
            var hasDataColumns = headers.Any(h => 
                h.Contains("supplier", StringComparison.OrdinalIgnoreCase) ||
                h.Contains("vendor", StringComparison.OrdinalIgnoreCase) ||
                h.Contains("amount", StringComparison.OrdinalIgnoreCase) ||
                h.Contains("date", StringComparison.OrdinalIgnoreCase));

            if (!hasDataColumns)
            {
                continue; 
            }

            
            for (int row = 2; row <= rowCount; row++)
            {
                var rowDict = new Dictionary<string, string>();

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
            }

     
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
}