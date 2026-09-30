using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CouncilSpending.Application.Commands.ProcessScrapedFile;
using CouncilSpending.Domain.Enums;
using CouncilSpending.Infrastructure.Persistence;

namespace CouncilSpending.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EtlController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<EtlController> _logger;
    private readonly SpendingDbContext _context; 

    public EtlController(IMediator mediator, ILogger<EtlController> logger, SpendingDbContext context)
    {
        _mediator = mediator;
        _logger = logger;
        _context = context;
        
    }

    /// <summary>
    /// Process a scraped file by ID
    /// </summary>
    /// <param name="fileId">The ID of the scraped file to process</param>
    /// <returns>Processing result with statistics</returns>
    [HttpPost("process")]
    public async Task<IActionResult> ProcessFile([FromQuery] int fileId)
    {
        if (fileId <= 0)
        {
            return BadRequest(new { message = "Invalid file ID" });
        }

        _logger.LogInformation("Received request to process file ID: {FileId}", fileId);

        // Create and send command
        var command = new ProcessScrapedFileCommand(fileId);
        var result = await _mediator.Send(command);

        if (!result.Success)
        {
            return BadRequest(new
            {
                message = result.Message,
                success = false
            });
        }

        return Ok(new
        {
            success = result.Success,
            message = result.Message,
            statistics = new
            {
                totalRows = result.TotalRows,
                newRows = result.NewRows,
                duplicateRows = result.DuplicateRows,
                skippedRows = result.SkippedRows
            }
        });
    }
    
    /// <summary>
    /// Process all pending scraped files
    /// </summary>
    [HttpPost("process-pending")]
    public async Task<IActionResult> ProcessAllPending()
    {
        _logger.LogInformation("Processing all pending files");

        try
        {
            var pendingFiles = await _context.ScrapedFiles
                .Where(f => f.Status == ProcessingStatus.Pending)
                .OrderBy(f => f.Id)
                .ToListAsync();

            if (!pendingFiles.Any())
            {
                return Ok(new { message = "No pending files to process", count = 0 });
            }

            var results = new List<object>();

            foreach (var file in pendingFiles)
            {
                _logger.LogInformation("Processing file ID: {FileId}", file.Id);
                
                try
                {
                    var command = new ProcessScrapedFileCommand(file.Id);
                    var result = await _mediator.Send(command);

                    results.Add(new
                    {
                        fileId = file.Id,
                        success = result.Success,
                        message = result.Message,
                        totalRows = result.TotalRows,
                        newRows = result.NewRows,
                        duplicateRows = result.DuplicateRows,
                        skippedRows = result.SkippedRows
                    });
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing file {FileId}", file.Id);
                    results.Add(new
                    {
                        fileId = file.Id,
                        success = false,
                        error = ex.Message
                    });
                }
            }

            return Ok(new
            {
                message = "Finished processing pending files",
                totalProcessed = results.Count,
                results
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing pending files");
            return StatusCode(500, new { message = "Error processing pending files", error = ex.Message });
        }
    }
}
