using System.Text;
using System.Security.Cryptography;
using System.Text.Json;
using MediatR;
using Microsoft.Extensions.Logging;
using CouncilSpending.Domain.Repositories;
using CouncilSpending.Domain.Services;
using CouncilSpending.Domain.Entities;
using CouncilSpending.Domain.ValueObjects;
using CouncilSpending.Domain.Enums;
using CouncilSpending.Application.Interfaces;

namespace CouncilSpending.Application.Commands.ProcessScrapedFile;

public class ProcessScrapedFileCommandHandler
    : IRequestHandler<ProcessScrapedFileCommand, ProcessScrapedFileResult>
{
    private readonly IScrapedFileRepository _scrapedFileRepository;
    private readonly ICouncilRepository _councilRepository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly IFileParserService _fileParser;
    //private readonly IDeduplicationService _deduplicationService;
    private readonly IBlobStorageService _blobStorage;
    private readonly ILogger<ProcessScrapedFileCommandHandler> _logger;

    private readonly ISearchService _searchService;

    public ProcessScrapedFileCommandHandler(
        IScrapedFileRepository scrapedFileRepository,
        ICouncilRepository councilRepository,
        ITransactionRepository transactionRepository,
        IFileParserService fileParser,
         ISearchService searchService,
        //IDeduplicationService deduplicationService,
        IBlobStorageService blobStorage,
        ILogger<ProcessScrapedFileCommandHandler> logger)
    {
        _scrapedFileRepository = scrapedFileRepository;
        _councilRepository = councilRepository;
        _transactionRepository = transactionRepository;
        _fileParser = fileParser;
        //_deduplicationService = deduplicationService;
        _blobStorage = blobStorage;
        _searchService = searchService;
        _logger = logger;
    }

    public async Task<ProcessScrapedFileResult> Handle(
    ProcessScrapedFileCommand request,
    CancellationToken cancellationToken)
    {
        string? tempFilePath = null;

        try
        {
            // STEP 1: Get the file from database
            _logger.LogInformation("Processing scraped file with ID: {FileId}", request.ScrapedFileId);

            var file = await _scrapedFileRepository.GetByIdAsync(request.ScrapedFileId, cancellationToken);

            if (file == null)
            {
                return new ProcessScrapedFileResult
                {
                    Success = false,
                    Message = $"Scraped file with ID {request.ScrapedFileId} not found"
                };
            }

            // STEP 2: Check if file is already processed
            if (file.Status == ProcessingStatus.Completed)
            {
                return new ProcessScrapedFileResult
                {
                    Success = false,
                    Message = "File has already been processed"
                };
            }

            // STEP 3: Get council information
            var council = await _councilRepository.GetWithSchemasAsync(file.CouncilId, cancellationToken);

            if (council == null)
            {
                return new ProcessScrapedFileResult
                {
                    Success = false,
                    Message = $"Council with ID {file.CouncilId} not found"
                };
            }

            // STEP 4: Get column mappings from schema
            var vendorField = council.GetVendorField();
            var amountField = council.GetAmountField();
            var dateFields = council.Schemas.Where(s => s.IsDateField).ToList();
            //var categoryField = council.GetCategoryField();
            var purposeField = council.GetPurposeField();

            DateTime? targetMonthStart = null;
            DateTime? targetMonthEnd = null;

            if (council.TemporalPattern == TemporalPattern.RollingCumulative)
            {
                targetMonthStart = file.TemporalCoverage.Start;
                targetMonthEnd = file.TemporalCoverage.End;

                _logger.LogInformation(
                    "Rolling cumulative file - will only process transactions between {Start} and {End}",
                    targetMonthStart,
                    targetMonthEnd);
            }


            if (vendorField == null || amountField == null || !dateFields.Any())
            {
                return new ProcessScrapedFileResult
                {
                    Success = false,
                    Message = "Council schema is missing required fields (vendor, amount, or date)"
                };
            }

            // STEP 5: Mark file as processing
            file.MarkAsProcessing();
            await _scrapedFileRepository.UpdateAsync(file, cancellationToken);

            // STEP 6: Download file from blob storage
            _logger.LogInformation("Downloading file from blob: {BlobPath}", file.BlobPath);

            // Extract blob path from URL
            var blobPath = ExtractBlobPath(file.BlobPath);

            // Create temp file path
            tempFilePath = Path.Combine(
                Path.GetTempPath(),
                "council-spending-etl",
                Guid.NewGuid().ToString(),
                file.Metadata.FileName);

            // Ensure directory exists
            var directory = Path.GetDirectoryName(tempFilePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            // Download from blob to temp location
            await _blobStorage.DownloadFileAsync(blobPath, tempFilePath, cancellationToken);

            _logger.LogInformation("File downloaded to: {TempPath}", tempFilePath);

            // STEP 7: Parse file
            _logger.LogInformation("Parsing file: {FileName}", file.Metadata.FileName);

            var rows = await _fileParser.ParseFileAsync(tempFilePath, cancellationToken);

            _logger.LogInformation("Parsed {RowCount} rows from file", rows.Count);

            // STEP 8: Process each row
            int processedCount = 0;
            int duplicateCount = 0;
            int skippedCount = 0;
            var transactionsToInsert = new List<Transaction>();

            foreach (var row in rows)
            {
                try
                {

                    var vendorName = row.GetValueOrDefault(vendorField.ColumnName, string.Empty);
                    var amountString = string.Empty;
                    var amountFields = council.Schemas.Where(s => s.IsAmountField).ToList();

                    foreach (var amtField in amountFields)
                    {
                        var value = row.GetValueOrDefault(amtField.ColumnName, string.Empty);
                        if (!string.IsNullOrWhiteSpace(value) && value != "0")
                        {
                            amountString = value;
                            _logger.LogDebug("Using amount from column '{Column}': {Amount}",
                                amtField.ColumnName, amountString);
                            break;
                        }
                    }
                    if (string.IsNullOrWhiteSpace(amountString))
                    {
                        amountString = row.GetValueOrDefault("Invoiced (Amoint)", "0");
                    }

                    if (string.IsNullOrWhiteSpace(amountString) || amountString == "0")
                    {
                        _logger.LogWarning("Empty/zero amount string for vendor {Vendor}. Raw value: '{AmountString}', All columns: {Columns}",
                            row.GetValueOrDefault(vendorField.ColumnName, "unknown"),
                            amountString,
                            string.Join(", ", row.Keys));
                    }
                    var amount = ParseAmount(amountString);

                    DateTime? transactionDate = null;
                    foreach (var dateField in dateFields)
                    {
                        var dateString = row.GetValueOrDefault(dateField.ColumnName, string.Empty);

                        if (!string.IsNullOrWhiteSpace(dateString))
                        {
                            transactionDate = ParseDate(dateString);

                            if (transactionDate.HasValue)
                            {
                                _logger.LogDebug("Successfully parsed date from column '{Column}': {Date}",
                                    dateField.ColumnName, transactionDate.Value);
                                break; // Found valid date, stop trying
                            }
                            else
                            {
                                _logger.LogDebug("Failed to parse date from column '{Column}', trying next date field. Value: {Value}",
                                    dateField.ColumnName, dateString);
                            }
                        }
                    }

                    if (!transactionDate.HasValue)
                    {
                        _logger.LogWarning("Failed to parse date from any date field, skipping row");
                        skippedCount++;
                        continue;
                    }



                    string? category = null;
                    var categoryFields = council.Schemas.Where(s => s.IsCategoryField).ToList();
                    foreach (var catField in categoryFields)
                    {
                        var catValue = row.GetValueOrDefault(catField.ColumnName, string.Empty);
                        if (!string.IsNullOrWhiteSpace(catValue))
                        {
                            category = catValue;
                            _logger.LogDebug("Using category from column '{Column}': {Category}",
                                catField.ColumnName, category);
                            break;
                        }
                    }

                    var purpose = purposeField != null
                        ? row.GetValueOrDefault(purposeField.ColumnName, string.Empty)
                        : null;

                    // Skip empty rows
                    var hasAnyData = row.Values.Any(v => !string.IsNullOrWhiteSpace(v));
                    if (!hasAnyData)
                    {
                        _logger.LogDebug("Skipping completely empty row");
                        skippedCount++;
                        continue;
                    }

                    if (string.IsNullOrWhiteSpace(vendorName))
                    {
                        vendorName = "NO VENDOR DATA AVAILABLE";
                        _logger.LogDebug("Row has no vendor name, using placeholder");
                    }


                    // Skip zero amounts (invalid)
                    if (amount == 0)
                    {
                        _logger.LogWarning("Invalid amount (zero): {Amount}", amountString);
                        skippedCount++;
                        continue;
                    }

                    if (amount < 0)
                    {
                        _logger.LogInformation(
                            "Negative amount detected (refund/credit): Vendor={Vendor}, Amount={Amount}, Date={Date}",
                            vendorName,
                            amount,
                            transactionDate.Value);
                    }





                    if (council.TemporalPattern == TemporalPattern.RollingCumulative)
                    {
                        if (transactionDate.Value < targetMonthStart || transactionDate.Value >= targetMonthEnd)
                        {
                            _logger.LogDebug("Skipping transaction outside target month: {Date}", transactionDate.Value);
                            skippedCount++;
                            continue;
                        }
                    }

                    // fingerprint from entire row for uniqueness

                    var monthKey = transactionDate.Value.ToString("yyyy-MM");
                    var fingerprintData = $"{council.Id}|{file.Id}|{monthKey}|{processedCount}";

                    var hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(fingerprintData));
                    var hashString = Convert.ToHexString(hashBytes).ToLowerInvariant();
                    var fingerprint = TransactionFingerprint.FromString(hashString);
                    var rowJson = JsonSerializer.Serialize(row);






                    var money = Money.Create(amount, "GBP");


                    var nativeData = JsonDocument.Parse(rowJson);


                    var transaction = Transaction.Create(
                        councilId: council.Id,
                        scrapedFileId: file.Id,
                        fingerprint: fingerprint,
                        nativeData: nativeData,
                        extractedDate: transactionDate.Value,
                        extractedVendor: vendorName,
                        extractedAmount: money,
                        extractedCategory: category,
                        extractedPurpose: purpose);

                    transactionsToInsert.Add(transaction);
                    processedCount++;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing row");
                    skippedCount++;

                }
            }


            if (transactionsToInsert.Any())
            {
                _logger.LogInformation("Inserting {Count} new transactions", transactionsToInsert.Count);
                await _transactionRepository.AddRangeAsync(transactionsToInsert, cancellationToken);

                // STEP 9: Index new transactions to Azure Search
                try
                {
                    _logger.LogInformation("Indexing {Count} transactions to Azure Search", transactionsToInsert.Count);

                    var searchDocuments = transactionsToInsert.Select(t => new TransactionSearchDocument
                    {
                        Id = t.Id.ToString(),
                        CouncilId = t.CouncilId,
                        CouncilName = council.DisplayName,
                        ExtractedDate = new DateTimeOffset(DateTime.SpecifyKind(t.ExtractedDate, DateTimeKind.Utc)),
                        ExtractedVendor = t.ExtractedVendor,
                        ExtractedAmount = (double)(t.ExtractedAmount?.Amount ?? 0),
                        ExtractedCategory = t.ExtractedCategory,
                        ExtractedPurpose = t.ExtractedPurpose,
                        FiscalYear = t.ExtractedDate.Month >= 4 ? t.ExtractedDate.Year : t.ExtractedDate.Year - 1
                    }).ToList();

                    await _searchService.IndexTransactionsBatchAsync(searchDocuments);
                    _logger.LogInformation("Successfully indexed {Count} transactions to Azure Search", searchDocuments.Count);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to index transactions to Azure Search - continuing anyway");
                   
                }
            }


            // STEP 10: Mark file as completed
            file.MarkAsCompleted(
                rowsTotal: rows.Count,
                rowsNew: processedCount,
                rowsDuplicate: duplicateCount,
                rowsSkipped: skippedCount);

            await _scrapedFileRepository.UpdateAsync(file, cancellationToken);

            // STEP 11: Update council's last scraped timestamp
            council.UpdateLastScraped(DateTime.UtcNow);
            await _councilRepository.UpdateAsync(council, cancellationToken);

            // STEP 12: Clean up temp file
            if (File.Exists(tempFilePath))
            {
                File.Delete(tempFilePath);
                _logger.LogInformation("Deleted temp file: {Path}", tempFilePath);
            }

            _logger.LogInformation(
                "Successfully processed file. Total: {Total}, New: {New}, Duplicates: {Duplicates}, Skipped: {Skipped}",
                rows.Count, processedCount, duplicateCount, skippedCount);

            return new ProcessScrapedFileResult
            {
                Success = true,
                Message = $"Successfully processed {council.DisplayName} file",
                TotalRows = rows.Count,
                NewRows = processedCount,
                DuplicateRows = duplicateCount,
                SkippedRows = skippedCount
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing scraped file {FileId}", request.ScrapedFileId);

            // Clean up temp file on error
            if (!string.IsNullOrEmpty(tempFilePath) && File.Exists(tempFilePath))
            {
                try
                {
                    File.Delete(tempFilePath);
                    _logger.LogInformation("Deleted temp file after error: {Path}", tempFilePath);
                }
                catch
                {

                }
            }

            // Try to mark file as failed
            try
            {
                var file = await _scrapedFileRepository.GetByIdAsync(request.ScrapedFileId, cancellationToken);
                if (file != null)
                {
                    var errorMessage = ex.Message.Length > 1000
                  ? ex.Message.Substring(0, 997) + "..."
                  : ex.Message;

                    file.MarkAsFailed(errorMessage);
                    await _scrapedFileRepository.UpdateAsync(file, cancellationToken);
                }
            }
            catch
            {

            }

            return new ProcessScrapedFileResult
            {
                Success = false,
                Message = $"Error: {ex.Message}"
            };
        }
    }

    private decimal ParseAmount(string amountString)
    {
        if (string.IsNullOrWhiteSpace(amountString))
        {
            return 0;
        }

        _logger.LogInformation("ParseAmount received: '{RawAmount}'", amountString);

        var cleaned = amountString
            .Replace("¬£", "")
            .Replace("Â", "")
            .Replace("£", "")
            .Replace("$", "")
            .Replace("€", "")
            .Replace(",", "")
            .Trim();


        bool isNegative = false;
        if (cleaned.StartsWith("(") && cleaned.EndsWith(")"))
        {
            isNegative = true;
            cleaned = cleaned.Trim('(', ')');
        }

        _logger.LogInformation("After cleaning: '{CleanedAmount}'", cleaned);

        if (decimal.TryParse(cleaned, out decimal amount))
        {
            var finalAmount = isNegative ? -amount : amount;
            _logger.LogInformation("Parsed successfully: {Amount}", finalAmount);
            return finalAmount;
        }

        _logger.LogWarning("Failed to parse amount: {Amount}", amountString);
        return 0;
    }

    private DateTime? ParseDate(string dateString)
    {
        if (string.IsNullOrWhiteSpace(dateString))
        {
            return null;
        }

        var trimmed = dateString.Trim();

        trimmed = System.Text.RegularExpressions.Regex.Replace(
            trimmed,
            @"\bSep\b",
            "Sept",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase);


        _logger.LogInformation("Attempting to parse date: '{DateString}'", trimmed);


        if (double.TryParse(trimmed, out double excelSerial))
        {
            if (excelSerial > 1 && excelSerial < 2958466)
            {
                try
                {

                    var excelEpoch = new DateTime(1899, 12, 30);
                    var parsedDate = excelEpoch.AddDays(excelSerial);

                    _logger.LogInformation("Parsed Excel serial number {Serial} -> {Date}",
                        excelSerial, parsedDate);

                    return DateTime.SpecifyKind(parsedDate, DateTimeKind.Utc);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to convert Excel serial: {Serial}", excelSerial);
                }
            }
        }


        var ukFormats = new[]
        {
            "dd/MM/yyyy",
            "d/M/yyyy",
            "dd/MM/yy",
            "d/M/yy",
            "dd-MMM-yy",
            "d-MMM-yy",
            "dd-MMM-yyyy",
            "d-MMM-yyyy",
            "dd-MM-yyyy",
            "d-M-yyyy",
            "dd.MM.yyyy",
            "dd MMMM yyyy"
        };

        var englishCulture = System.Globalization.CultureInfo.GetCultureInfo("en-GB");

        foreach (var format in ukFormats)
        {
            if (DateTime.TryParseExact(
                trimmed,
                format,
                englishCulture,
                System.Globalization.DateTimeStyles.None,
                out DateTime parsedDate))
            {
                _logger.LogInformation("Successfully parsed '{DateString}' using format '{Format}' -> {ParsedDate}",
                    trimmed, format, parsedDate);
                return DateTime.SpecifyKind(parsedDate, DateTimeKind.Utc);
            }
        }

        var isoFormats = new[] { "yyyy-MM-ddTHH:mm:ss.fff", "yyyy-MM-dd", "yyyy/MM/dd", "yyyyMMdd" };

        foreach (var format in isoFormats)
        {
            if (DateTime.TryParseExact(trimmed, format,
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out DateTime parsed))
            {
                _logger.LogInformation("Successfully parsed '{DateString}' using ISO format '{Format}' -> {ParsedDate}",
                    trimmed, format, parsed);
                return DateTime.SpecifyKind(parsed, DateTimeKind.Utc);
            }
        }

        _logger.LogWarning("Failed to parse date: '{DateString}'. Tried all formats.", trimmed);
        return null;
    }

    /// <summary>
    /// Extract blob path from full URL
    /// </summary>
    private string ExtractBlobPath(string blobUrl)
    {


        var uri = new Uri(blobUrl);
        var segments = uri.Segments;


        var pathParts = segments.Skip(2).Select(s => s.TrimEnd('/')).ToList();
        return string.Join("/", pathParts);
    }
}
