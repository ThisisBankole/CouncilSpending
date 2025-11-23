using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CouncilSpending.Application.Commands.Admin.TriggerCouncilScrape;
using CouncilSpending.Application.Queries.Admin.GetScrapeJobs;

namespace CouncilSpending.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AdminController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<AdminController> _logger;

    public AdminController(IMediator mediator, ILogger<AdminController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpPost("scrape/trigger")]
    public async Task<IActionResult> TriggerScrape([FromBody] TriggerScrapeRequest request)
    {
        var userId = User.FindFirst("sub")?.Value 
                     ?? User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")?.Value
                     ?? "unknown";

        var command = new TriggerCouncilScrapeCommand
        {
            CouncilId = request.CouncilId,
            Month = request.Month,
            Year = request.Year,
            TriggeredBy = userId
        };

        var result = await _mediator.Send(command);

        if (!result.Success)
        {
            return BadRequest(new { message = result.Message });
        }

        return Ok(new
        {
            success = true,
            message = result.Message,
            jobId = result.JobId
        });
    }


    [HttpGet("scrape/jobs")]
    public async Task<IActionResult> GetScrapeJobs(
        [FromQuery] string? status = null,
        [FromQuery] int? councilId = null,
        [FromQuery] int limit = 50)
    {
        var query = new GetScrapeJobsQuery
        {
            Status = status,
            CouncilId = councilId,
            Limit = limit
        };

        var result = await _mediator.Send(query);

        return Ok(result.Jobs);
    }
}

public record TriggerScrapeRequest(int CouncilId, string Month, int Year);