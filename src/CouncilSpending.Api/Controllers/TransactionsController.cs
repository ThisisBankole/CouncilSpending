

using Microsoft.AspNetCore.Mvc;
using CouncilSpending.Domain.Repositories;

namespace CouncilSpending.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly ICouncilRepository _councilRepository;
    private readonly ILogger<TransactionsController> _logger;

    public TransactionsController(
        ITransactionRepository transactionRepository,
        ICouncilRepository councilRepository,
        ILogger<TransactionsController> logger)
    {
        _transactionRepository = transactionRepository;
        _councilRepository = councilRepository;
        _logger = logger;
    }

    /// <summary>
    /// Get transactions for a council (e.g., /api/transactions?council=salford&startDate=2025-09-01&endDate=2025-09-30)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetTransactions(
        [FromQuery] string? council = null,
        [FromQuery] string? startDate = null,
        [FromQuery] string? endDate = null)
    {
        if (string.IsNullOrEmpty(council))
        {
            return BadRequest(new { message = "Council parameter is required" });
        }

        var councilEntity = await _councilRepository.GetBySlugAsync(council);

        if (councilEntity == null)
        {
            return NotFound(new { message = $"Council '{council}' not found" });
        }
        
        // Parse dates and convert to UTC
        DateTime? parsedStartDate = null;
        DateTime? parsedEndDate = null;

        if (!string.IsNullOrEmpty(startDate))
        {
            if (DateTime.TryParse(startDate, out var tempStart))
            {
                parsedStartDate = DateTime.SpecifyKind(tempStart, DateTimeKind.Utc);
            }
        }

        if (!string.IsNullOrEmpty(endDate))
        {
            if (DateTime.TryParse(endDate, out var tempEnd))
            {
                parsedEndDate = DateTime.SpecifyKind(tempEnd, DateTimeKind.Utc);
            }
        }

        var transactions = await _transactionRepository.GetByCouncilAsync(
            councilEntity.Id, 
            parsedStartDate,
            parsedEndDate);

        return Ok(new
        {
            Council = councilEntity.DisplayName,
            Count = transactions.Count,
            StartDate = parsedStartDate,
            EndDate = parsedEndDate,
            Transactions = transactions.Select(t => new
            {
                t.Id,
                Date = t.ExtractedDate,
                Vendor = t.ExtractedVendor,
                Amount = t.ExtractedAmount.Amount,
                Currency = t.ExtractedAmount.Currency,
                Category = t.ExtractedCategory,
                NativeData = t.NativeData // Full original CSV row
            })
        });
    }

    /// <summary>
    /// Search transactions by vendor name (e.g., /api/transactions/search?vendor=Reed&council=salford)
    /// </summary>
    [HttpGet("search")]
    public async Task<IActionResult> SearchByVendor(
        [FromQuery] string vendor,
        [FromQuery] string? council = null)
    {
        if (string.IsNullOrEmpty(vendor))
        {
            return BadRequest(new { message = "Vendor parameter is required" });
        }

        int? councilId = null;
        
        if (!string.IsNullOrEmpty(council))
        {
            var councilEntity = await _councilRepository.GetBySlugAsync(council);
            if (councilEntity != null)
            {
                councilId = councilEntity.Id;
            }
        }

        var transactions = await _transactionRepository.SearchByVendorAsync(vendor, councilId);

        return Ok(new
        {
            SearchTerm = vendor,
            Council = council,
            Count = transactions.Count,
            Transactions = transactions.Select(t => new
            {
                t.Id,
                Date = t.ExtractedDate,
                Vendor = t.ExtractedVendor,
                Amount = t.ExtractedAmount.Amount,
                Currency = t.ExtractedAmount.Currency,
                Category = t.ExtractedCategory
            })
        });
    }

    /// <summary>
    /// Get council spending summary (e.g., /api/transactions/summary?council=salford)
    /// </summary>
    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary([FromQuery] string council)
    {
        if (string.IsNullOrEmpty(council))
        {
            return BadRequest(new { message = "Council parameter is required" });
        }

        var councilEntity = await _councilRepository.GetBySlugAsync(council);
        
        if (councilEntity == null)
        {
            return NotFound(new { message = $"Council '{council}' not found" });
        }

        var count = await _transactionRepository.GetCountByCouncilAsync(councilEntity.Id);
        var total = await _transactionRepository.GetTotalAmountByCouncilAsync(councilEntity.Id);

        return Ok(new
        {
            Council = councilEntity.DisplayName,
            TransactionCount = count,
            TotalSpent = total,
            Currency = "GBP"
        });
    }
}