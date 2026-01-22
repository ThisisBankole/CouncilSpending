
using Microsoft.AspNetCore.Mvc;
using CouncilSpending.Domain.Repositories;
using System.Text;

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
    /// Get transactions with advanced filtering
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetTransactions(
        [FromQuery] string? council = null,
        [FromQuery] List<int>? councilIds = null,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        [FromQuery] int? fiscalYear = null,
        [FromQuery] decimal? minAmount = null,
        [FromQuery] decimal? maxAmount = null,
        [FromQuery] string? vendorSearch = null,
        [FromQuery] string? category = null,
        [FromQuery] string sortBy = "date",
        [FromQuery] string sortOrder = "desc",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 50;

        if (!string.IsNullOrEmpty(council) && (councilIds == null || !councilIds.Any()))
        {
            var councilEntity = await _councilRepository.GetBySlugAsync(council);
            if (councilEntity == null)
            {
                return NotFound(new { message = $"Council '{council}' not found" });
            }
            councilIds = new List<int> { councilEntity.Id };
        }

        DateTime? startDateUtc = startDate.HasValue
            ? DateTime.SpecifyKind(startDate.Value, DateTimeKind.Utc)
            : null;

        DateTime? endDateUtc = endDate.HasValue
            ? DateTime.SpecifyKind(endDate.Value, DateTimeKind.Utc)
            : null;

        var (transactions, totalCount) = await _transactionRepository.GetFilteredTransactionsAsync(
            councilIds,
            startDateUtc,
            endDateUtc,
            minAmount,
            maxAmount,
            vendorSearch,
            category,
            fiscalYear,
            sortBy,
            sortOrder,
            page,
            pageSize);

        var councilName = "All Councils";
        if (councilIds?.Any() == true)
        {
            var councilEntity = await _councilRepository.GetByIdAsync(councilIds.First());
            councilName = councilEntity?.DisplayName ?? "Unknown";
        }

        var coverageStartDate = transactions.Any() ? transactions.Min(t => t.ExtractedDate) : (DateTime?)null;
        var coverageEndDate = transactions.Any() ? transactions.Max(t => t.ExtractedDate) : (DateTime?)null;

        return Ok(new
        {
            Council = councilName,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
            CoverageStartDate = coverageStartDate,
            CoverageEndDate = coverageEndDate,
            Transactions = transactions.Select(t => new
            {
                t.Id,
                Date = t.ExtractedDate,
                Vendor = t.ExtractedVendor,
                Amount = t.ExtractedAmount?.Amount ?? 0,
                Currency = t.ExtractedAmount?.Currency ?? "GBP",
                Category = t.ExtractedCategory,
                Purpose = t.ExtractedPurpose,
                CouncilName = t.Council.DisplayName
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
                Category = t.ExtractedCategory,
                Purpose = t.ExtractedPurpose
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

    /// <summary>
    /// Get transaction details by ID (e.g., /api/transactions/12345)
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetTransactionDetails(int id)
    {
        var transaction = await _transactionRepository.GetByIdAsync(id);

        if (transaction == null)
        {
            return NotFound(new { message = $"Transaction with ID {id} not found" });
        }

        var council = await _councilRepository.GetByIdAsync(transaction.CouncilId);

        // Parse JsonDocument to dictionary and clean up
        var cleanedData = new Dictionary<string, string>();

        if (transaction.NativeData != null)
        {
            foreach (var property in transaction.NativeData.RootElement.EnumerateObject())
            {
                var key = property.Name;
                var value = property.Value.GetString() ?? "";


                if (key.Equals("Transaction Number", StringComparison.OrdinalIgnoreCase))
                {

                    value = value
                        .Replace("£", "")
                        .Replace(",", "")
                        .Replace(".00", "")
                        .Trim();
                }

                cleanedData[key] = value;
            }
        }

        return Ok(new
        {
            CouncilName = council?.DisplayName ?? "Unknown",
            NativeData = cleanedData
        });
    }


    /// <summary>
    /// Get available fiscal years for a council
    /// </summary>
    [HttpGet("fiscal-years")]
    public async Task<IActionResult> GetAvailableFiscalYears([FromQuery] string? council = null)
    {
        int? councilId = null;

        if (!string.IsNullOrEmpty(council))
        {
            var councilEntity = await _councilRepository.GetBySlugAsync(council);
            if (councilEntity == null)
            {
                return NotFound(new { message = $"Council '{council}' not found" });
            }
            councilId = councilEntity.Id;
        }

        var fiscalYears = await _transactionRepository.GetAvailableFiscalYearsAsync(councilId);

        return Ok(new
        {
            Council = council,
            FiscalYears = fiscalYears.Select(fy => new
            {
                Value = fy,
                Label = $"{fy}-{(fy + 1).ToString().Substring(2)}" // e.g., "2024-25"
            })
        });
    }


    /// <summary>
    /// Export transactions as CSV
    /// </summary>
    [HttpGet("export")]
    public async Task<IActionResult> ExportTransactions(
        [FromQuery] string? council = null,
        [FromQuery] List<int>? councilIds = null,
        [FromQuery] int? fiscalYear = null,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        [FromQuery] decimal? minAmount = null,
        [FromQuery] decimal? maxAmount = null,
        [FromQuery] string? vendorSearch = null,
        [FromQuery] string? category = null)
    {
        if (!string.IsNullOrEmpty(council) && (councilIds == null || !councilIds.Any()))
        {
            var councilEntity = await _councilRepository.GetBySlugAsync(council);
            if (councilEntity == null)
            {
                return NotFound(new { message = $"Council '{council}' not found" });
            }
            councilIds = new List<int> { councilEntity.Id };
        }

        DateTime? startDateUtc = startDate.HasValue
            ? DateTime.SpecifyKind(startDate.Value, DateTimeKind.Utc)
            : null;

        DateTime? endDateUtc = endDate.HasValue
            ? DateTime.SpecifyKind(endDate.Value, DateTimeKind.Utc)
            : null;

        // Get ALL transactions
        var (transactions, _) = await _transactionRepository.GetFilteredTransactionsAsync(
            councilIds,
            startDateUtc,
            endDateUtc,
            minAmount,
            maxAmount,
            vendorSearch,
            category,
            fiscalYear,
            "date",
            "desc",
            1,
            int.MaxValue); 

        // Build CSV
        var csv = new StringBuilder();
        csv.AppendLine("Date,Vendor,Amount,Currency,Category,Purpose,Council");

        foreach (var t in transactions)
        {
            csv.AppendLine($"\"{t.ExtractedDate:yyyy-MM-dd}\",\"{EscapeCsv(t.ExtractedVendor)}\",\"{t.ExtractedAmount?.Amount ?? 0}\",\"{t.ExtractedAmount?.Currency ?? "GBP"}\",\"{EscapeCsv(t.ExtractedCategory)}\",\"{EscapeCsv(t.ExtractedPurpose)}\",\"{t.Council.DisplayName}\"");
        }

        var bytes = Encoding.UTF8.GetBytes(csv.ToString());
        var fileName = $"council-spending-{DateTime.UtcNow:yyyy-MM-dd}.csv";

        return File(bytes, "text/csv", fileName);
    }

    private string EscapeCsv(string? value)
    {
        if (string.IsNullOrEmpty(value)) return "";
        return value.Replace("\"", "\"\"");
    }


}