using MediatR;
using Microsoft.AspNetCore.Mvc;
using CouncilSpending.Application.Commands.ProcessScrapedFile;

namespace CouncilSpending.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EtlController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<EtlController> _logger;

    public EtlController(IMediator mediator, ILogger<EtlController> logger)
    {
        _mediator = mediator;
        _logger = logger;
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
                duplicateRows = result.DuplicateRows
            }
        });
    }
}