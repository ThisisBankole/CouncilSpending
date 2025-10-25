using CouncilSpending.Domain.Entities;

namespace CouncilSpending.Application.Interfaces;

public interface IFileParserService
{
    /// <summary>
    /// Parse a CSV file and return rows as dictionaries
    /// </summary>
    Task<List<Dictionary<string, string>>> ParseCsvAsync(
        string filePath, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Parse an XLSX file and return rows as dictionaries
    /// </summary>
    Task<List<Dictionary<string, string>>> ParseXlsxAsync(
        string filePath, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Parse any file (auto-detects format from extension)
    /// </summary>
    Task<List<Dictionary<string, string>>> ParseFileAsync(
        string filePath,
        CancellationToken cancellationToken = default);
}