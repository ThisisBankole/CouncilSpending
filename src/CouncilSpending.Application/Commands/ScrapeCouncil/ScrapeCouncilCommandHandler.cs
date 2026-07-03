using MediatR;
using Microsoft.Extensions.Logging;
using CouncilSpending.Application.Interfaces;
using CouncilSpending.Domain.Repositories;
using CouncilSpending.Domain.Entities;
using CouncilSpending.Domain.ValueObjects;
using CouncilSpending.Domain.Enums;
using System.Net.Http.Json;

namespace CouncilSpending.Application.Commands.ScrapeCouncil;

public class ScrapeCouncilCommandHandler 
    : IRequestHandler<ScrapeCouncilCommand, ScrapeCouncilResult>
{
    private readonly ICouncilRepository _councilRepository;
    private readonly IScrapedFileRepository _scrapedFileRepository;
    private readonly IEnumerable<ICouncilScraperService> _scrapers;
    private readonly IBlobStorageService _blobStorage;
    private readonly ILogger<ScrapeCouncilCommandHandler> _logger;

    public ScrapeCouncilCommandHandler(
        ICouncilRepository councilRepository,
        IScrapedFileRepository scrapedFileRepository,
        IEnumerable<ICouncilScraperService> scrapers,
        IBlobStorageService blobStorage,
        ILogger<ScrapeCouncilCommandHandler> logger)
    {
        _councilRepository = councilRepository;
        _scrapedFileRepository = scrapedFileRepository;
        _scrapers = scrapers;
        _blobStorage = blobStorage;
        _logger = logger;
    }

    public async Task<ScrapeCouncilResult> Handle(
        ScrapeCouncilCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation(
                "Starting scrape for council: {Council}, month: {Month}, year: {Year}",
                request.CouncilSlug,
                request.Month,
                request.Year);

           
            var council = await _councilRepository.GetBySlugAsync(
                request.CouncilSlug, 
                cancellationToken);

            if (council == null)
            {
                return new ScrapeCouncilResult
                {
                    Success = false,
                    Message = $"Council '{request.CouncilSlug}' not found"
                };
            }

            if (council.Slug == "barking-and-dagenham" || 
                council.Slug == "greenwich" ||
                council.Slug == "hammersmith-and-fulham" ||
                council.Slug == "merton" )
            {
                _logger.LogInformation("Delegating scrape to homelab for {Council}", council.Slug);
            
                try
                {
                    using var httpClient = new HttpClient();
                    var response = await httpClient.PostAsJsonAsync(
                        $"https://scraper.arrakis.house/api/scrape/{council.Slug}",
                        new { CouncilId = council.Id, Month = request.Month, Year = request.Year },
                        cancellationToken);
                    
                    if (response.IsSuccessStatusCode)
                    {
                        _logger.LogInformation("Homelab scraper completed successfully");

                        // The homelab service stores the file and the scraped_files row
                        // itself; find that row so the ETL pipeline can process it.
                        var monthNumber = GetMonthNumber(request.Month);
                        var councilFiles = await _scrapedFileRepository.GetByCouncilAsync(
                            council.Id, cancellationToken);
                        var delegatedFile = councilFiles
                            .Where(f => f.TemporalCoverage.Start.Year == request.Year
                                && f.TemporalCoverage.Start.Month == monthNumber)
                            .OrderByDescending(f => f.Id)
                            .FirstOrDefault();

                        return new ScrapeCouncilResult
                        {
                            Success = true,
                            ScrapedFileId = delegatedFile?.Id ?? 0,
                            Message = "Delegated to homelab scraper successfully"
                        };
                    }
                    else
                    {
                        var error = await response.Content.ReadAsStringAsync(cancellationToken);
                        _logger.LogError("Homelab scraper failed: {Error}", error);
                        return new ScrapeCouncilResult
                        {
                            Success = false,
                            Message = $"Homelab scraper failed: {error}"
                        };
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error calling homelab scraper");
                    return new ScrapeCouncilResult
                    {
                        Success = false,
                        Message = $"Error calling homelab scraper: {ex.Message}"
                    };
                }
            }

            // Find scraper that can handle this council
            var scraper = _scrapers.FirstOrDefault(s => s.CanHandle(request.CouncilSlug));

            if (scraper == null)
            {
                return new ScrapeCouncilResult
                {
                    Success = false,
                    Message = $"No scraper available for council '{request.CouncilSlug}'"
                };
            }

            _logger.LogInformation(
                "Found scraper: {ScraperType}",
                scraper.GetType().Name);

            // Scrape the file (downloads to temp location)
            var localFilePath = await scraper.ScrapeAsync(
                request.Month,
                request.Year,
                cancellationToken);

            _logger.LogInformation(
                "File scraped successfully: {Path}",
                localFilePath);

            // Read file content for metadata
            var fileBytes = await File.ReadAllBytesAsync(localFilePath, cancellationToken);
            
            // Create file metadata
            var fileName = council.TemporalPattern == TemporalPattern.Quarterly 
                ? $"{GetQuarterFromMonth(request.Month).ToLower()}-{request.Year}.{GetFileExtension(council.FileFormat)}"
                : $"{request.Month}-{request.Year}.{GetFileExtension(council.FileFormat)}";
                
            var metadata = FileMetadata.Create(
                fileName,
                fileBytes,
                council.FileFormat,
                DateTime.UtcNow);

            _logger.LogInformation(
                "File metadata created. Hash: {Hash}, Size: {Size}",
                metadata.FileHash,
                metadata.FileSizeBytes);

            // Check if we already have this file
            if (council.TemporalPattern != TemporalPattern.RollingCumulative)
            
            {
                var existingFile = await _scrapedFileRepository.GetByFileHashAsync(
                    metadata.FileHash,
                    cancellationToken);

                if (existingFile != null)
                {
                    // Clean up temp file
                    File.Delete(localFilePath);

                    _logger.LogInformation(
                        "File already exists in database (ID: {Id})",
                        existingFile.Id);

                    return new ScrapeCouncilResult
                    {
                        Success = true,
                        Message = "File already scraped (duplicate)",
                        ScrapedFileId = existingFile.Id,
                        BlobUrl = existingFile.BlobPath,
                        FileName = metadata.FileName,
                        FileSizeBytes = metadata.FileSizeBytes
                    };
                }
            }

            // Upload to blob storage
            var blobPath = $"{request.CouncilSlug}/{fileName}";
            
            _logger.LogInformation(
                "Uploading to blob storage: {BlobPath}",
                blobPath);

            var blobUrl = await _blobStorage.UploadFileAsync(
                localFilePath,
                blobPath,
                cancellationToken);

            _logger.LogInformation("Upload successful: {BlobUrl}", blobUrl);

            // Create temporal coverage (date range)
            //var monthNumber = GetMonthNumber(request.Month);
            var temporalCoverage = DateRange.CreateMonth(request.Year, GetMonthNumber(request.Month));

            _logger.LogInformation(
                "Temporal coverage: {Coverage}",
                temporalCoverage);

            // Create ScrapedFile entity
            var scrapedFile = ScrapedFile.Create(
                councilId: council.Id,
                blobPath: blobUrl,
                metadata: metadata,
                temporalCoverage: temporalCoverage);

            await _scrapedFileRepository.AddAsync(scrapedFile, cancellationToken);

            // Clean up temp file
            File.Delete(localFilePath);

            _logger.LogInformation(
                "Scraping complete. ScrapedFile ID: {Id}",
                scrapedFile.Id);

            return new ScrapeCouncilResult
            {
                Success = true,
                Message = $"Successfully scraped {council.DisplayName} for {request.Month} {request.Year}",
                ScrapedFileId = scrapedFile.Id,
                BlobUrl = blobUrl,
                FileName = fileName,
                FileSizeBytes = metadata.FileSizeBytes
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error scraping {Council} for {Month} {Year}",
                request.CouncilSlug,
                request.Month,
                request.Year);

            return new ScrapeCouncilResult
            {
                Success = false,
                Message = $"Error: {ex.Message}"
            };
        }
    }


    private string GetQuarterFromMonth(string month)
    {
        return month.ToLower() switch
        {
            "january" or "february" or "march" => "Q4",
            "april" or "may" or "june" => "Q1",
            "july" or "august" or "september" => "Q2",
            "october" or "november" or "december" => "Q3",
            _ => "Q1"
        };
    }

    private string GetFileExtension(Domain.Enums.FileFormat format)
    {
        return format switch
        {
            Domain.Enums.FileFormat.Csv => "csv",
            Domain.Enums.FileFormat.Xlsx => "xlsx",
            Domain.Enums.FileFormat.Pdf => "pdf",
            _ => "csv"
        };
    }

    private int GetMonthNumber(string month)
    {
        return month.ToLowerInvariant() switch
        {
            "january" or "jan" => 1,
            "february" or "feb" => 2,
            "march" or "mar" => 3,
            "april" or "apr" => 4,
            "may" => 5,
            "june" or "jun" => 6,
            "july" or "jul" => 7,
            "august" or "aug" => 8,
            "september" or "sep" => 9,
            "october" or "oct" => 10,
            "november" or "nov" => 11,
            "december" or "dec" => 12,
            _ => throw new ArgumentException($"Invalid month: {month}")
        };
    }
}