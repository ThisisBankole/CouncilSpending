using CouncilSpending.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace CouncilSpending.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PublicSpendingController : ControllerBase
{
    private readonly ContractFinderImporterService _importerService;
    private readonly ILogger<PublicSpendingController> _logger;

    public PublicSpendingController(
        ContractFinderImporterService importerService,
        ILogger<PublicSpendingController> logger)
    {
        _importerService = importerService;
        _logger = logger;
    }

    [HttpPost("import")]
    public async Task<IActionResult> ImportContracts([FromQuery] string fiscalYear)
    {
        if (string.IsNullOrEmpty(fiscalYear))
            return BadRequest("Fiscal year is required");

        _logger.LogInformation("Starting import for fiscal year {FiscalYear}", fiscalYear);

        await _importerService.ImportContractsAsync(fiscalYear);

        return Ok(new { message = $"Import completed for fiscal year {fiscalYear}" });
    }

    [HttpGet("test")]
    public IActionResult Test()
    {
        return Ok(new { message = "Public Spending API is working" });
    }
}