using MediatR;
using Microsoft.AspNetCore.Mvc;
using CouncilSpending.Application.Commands.ScrapeCouncil;
using CouncilSpending.Domain.Repositories;
using CouncilSpending.Domain.Enums;

namespace CouncilSpending.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ScraperController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICouncilRepository _councilRepository;
    private readonly IScrapedFileRepository _scrapedFileRepository; 
    private readonly ILogger<ScraperController> _logger;

    public ScraperController(
        IMediator mediator,
        ICouncilRepository councilRepository,
        IScrapedFileRepository scrapedFileRepository,
        ILogger<ScraperController> logger)
    {
        _mediator = mediator;
        _councilRepository = councilRepository;
        _scrapedFileRepository = scrapedFileRepository;
        _logger = logger;
    }

    /// <summary>
    /// Scrape a specific month's spending data from a council
    /// </summary>
    /// <param name="council">Council slug (e.g., "salford")</param>
    /// <param name="month">Month name (e.g., "april", "september")</param>
    /// <param name="year">Year (default: 2025)</param>
    [HttpPost("scrape")]
    public async Task<IActionResult> ScrapeCouncil(
        [FromQuery] string council,
        [FromQuery] string month,
        [FromQuery] int year = 2025)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(council))
            {
                return BadRequest(new { message = "Council parameter is required" });
            }

            if (string.IsNullOrWhiteSpace(month))
            {
                return BadRequest(new { message = "Month parameter is required" });
            }

            _logger.LogInformation(
                "Scrape request received: council={Council}, month={Month}, year={Year}",
                council,
                month,
                year);

            var command = new ScrapeCouncilCommand
            {
                CouncilSlug = council.ToLowerInvariant(),
                Month = month.ToLowerInvariant(),
                Year = year
            };

            var result = await _mediator.Send(command);

            if (!result.Success)
            {
                return BadRequest(new
                {
                    success = false,
                    message = result.Message
                });
            }

            return Ok(new
            {
                success = true,
                message = result.Message,
                scrapedFileId = result.ScrapedFileId,
                blobUrl = result.BlobUrl,
                fileName = result.FileName,
                fileSizeBytes = result.FileSizeBytes
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in scrape endpoint");
            return StatusCode(500, new
            {
                success = false,
                message = "Internal server error",
                error = ex.Message
            });
        }
    }

    /// <summary>
    /// Get all scraped files
    /// </summary>
    [HttpGet("files")]
    public async Task<IActionResult> GetScrapedFiles(
        [FromQuery] string? council = null,
        [FromQuery] string? status = null)
    {
        try
        {
            // If council specified, get by council
            if (!string.IsNullOrWhiteSpace(council))
            {
                var councilEntity = await _councilRepository.GetBySlugAsync(council);
                
                if (councilEntity == null)
                {
                    return NotFound(new { message = $"Council '{council}' not found" });
                }

                var files = await _scrapedFileRepository.GetByCouncilAsync(councilEntity.Id);
                
                return Ok(new
                {
                    council = councilEntity.DisplayName,
                    count = files.Count,
                    files = files.Select(f => new
                    {
                        id = f.Id,
                        fileName = f.Metadata.FileName,
                        fileHash = f.Metadata.FileHash,
                        fileSizeBytes = f.Metadata.FileSizeBytes,
                        scrapedAt = f.Metadata.ScrapedAt,
                        status = f.Status.ToString(),
                        coverageStart = f.TemporalCoverage.Start,
                        coverageEnd = f.TemporalCoverage.End,
                        rowsTotal = f.RowsTotal,
                        rowsNew = f.RowsNew,
                        rowsDuplicate = f.RowsDuplicate,
                        rowsSkipped = f.RowsSkipped,
                        blobUrl = f.BlobPath
                    })
                });
            }

            // If status specified, get by status
            if (!string.IsNullOrWhiteSpace(status))
            {
                if (!Enum.TryParse<ProcessingStatus>(status, true, out var statusEnum))
                {
                    return BadRequest(new { message = $"Invalid status: {status}" });
                }

                var files = await _scrapedFileRepository.GetByStatusAsync(statusEnum);
                
                return Ok(new
                {
                    status = statusEnum.ToString(),
                    count = files.Count,
                    files = files.Select(f => new
                    {
                        id = f.Id,
                        council = f.Council.DisplayName,
                        fileName = f.Metadata.FileName,
                        scrapedAt = f.Metadata.ScrapedAt,
                        status = f.Status.ToString(),
                        coverageStart = f.TemporalCoverage.Start,
                        coverageEnd = f.TemporalCoverage.End
                    })
                });
            }

            
            var pendingFiles = await _scrapedFileRepository.GetPendingFilesAsync();
            
            return Ok(new
            {
                message = "Showing pending files (use ?council=X or ?status=X to filter)",
                count = pendingFiles.Count,
                files = pendingFiles.Select(f => new
                {
                    id = f.Id,
                    council = f.Council.DisplayName,
                    fileName = f.Metadata.FileName,
                    scrapedAt = f.Metadata.ScrapedAt,
                    coverageStart = f.TemporalCoverage.Start,
                    coverageEnd = f.TemporalCoverage.End
                })
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting scraped files");
            return StatusCode(500, new
            {
                success = false,
                message = "Internal server error"
            });
        }
    }
}
