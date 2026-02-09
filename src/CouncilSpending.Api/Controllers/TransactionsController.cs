using Microsoft.AspNetCore.Mvc;
using CouncilSpending.Domain.Repositories;
using CouncilSpending.Application.Interfaces;
using System.Text;

namespace CouncilSpending.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly ICouncilRepository _councilRepository;
    private readonly ISearchService _searchService;
    private readonly ILogger<TransactionsController> _logger;

    public TransactionsController(
        ITransactionRepository transactionRepository,
        ICouncilRepository councilRepository,
        ISearchService searchService,
        ILogger<TransactionsController> logger)
    {
        _transactionRepository = transactionRepository;
        _councilRepository = councilRepository;
        _searchService = searchService;
        _logger = logger;
    }

    /// <summary>
    /// Get transactions
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetTransactions(
        [FromQuery] string? council = null,
        [FromQuery] int? fiscalYear = null,
        [FromQuery] string? vendorSearch = null,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 50;

        int? councilId = null;
        string councilName = "All Councils";

        if (!string.IsNullOrEmpty(council))
        {
            var councilEntity = await _councilRepository.GetBySlugAsync(council);
            if (councilEntity == null)
            {
                return NotFound(new { message = $"Council '{council}' not found" });
            }
            councilId = councilEntity.Id;
            councilName = councilEntity.DisplayName;
        }

        if (startDate.HasValue && startDate.Value.Kind != DateTimeKind.Utc)
        {
            startDate = DateTime.SpecifyKind(startDate.Value, DateTimeKind.Utc);
        }

        if (endDate.HasValue && endDate.Value.Kind != DateTimeKind.Utc)
        {
            endDate = DateTime.SpecifyKind(endDate.Value, DateTimeKind.Utc);
        }

        // Query Azure Search instead of PostgreSQL
        var searchQuery = new SearchQueryDto
        {
            SearchText = vendorSearch,
            CouncilId = councilId,
            FiscalYear = fiscalYear,
            StartDate = startDate,
            EndDate = endDate,
            Page = page,
            PageSize = pageSize
        };

        var searchResults = await _searchService.SearchTransactionsAsync(searchQuery);

        return Ok(new
        {
            Council = councilName,
            TotalCount = searchResults.TotalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = (int)Math.Ceiling(searchResults.TotalCount / (double)pageSize),
            Transactions = searchResults.Results.Select(t => new
            {
                Id = int.Parse(t.Id),
                Date = t.ExtractedDate.DateTime,
                Vendor = t.ExtractedVendor,
                Amount = t.ExtractedAmount,
                Currency = "GBP",
                Category = t.ExtractedCategory,
                Purpose = t.ExtractedPurpose,
                CouncilName = t.CouncilName
            })
        });
    }

    /// <summary>
    /// Search transactions by vendor name 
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

        // Use Azure Search
        var searchQuery = new SearchQueryDto
        {
            SearchText = vendor,
            CouncilId = councilId,
            Page = 1,
            PageSize = 1000
        };

        var searchResults = await _searchService.SearchTransactionsAsync(searchQuery);

        return Ok(new
        {
            SearchTerm = vendor,
            Council = council,
            Count = searchResults.TotalCount,
            Transactions = searchResults.Results.Select(t => new
            {
                Id = int.Parse(t.Id),
                Date = t.ExtractedDate.DateTime,
                Vendor = t.ExtractedVendor,
                Amount = t.ExtractedAmount,
                Currency = "GBP",
                Category = t.ExtractedCategory,
                Purpose = t.ExtractedPurpose
            })
        });
    }

    /// <summary>
    /// Get council spending summary 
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
    /// Get transaction details by ID 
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
    /// Get available fiscal years 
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
                Label = $"{fy}-{(fy + 1).ToString().Substring(2)}"
            })
        });
    }

    /// <summary>
    /// Export transactions as CSV 
    /// </summary>
    [HttpGet("export")]
    public async Task<IActionResult> ExportTransactions(
        [FromQuery] string? council = null,
        [FromQuery] int? fiscalYear = null,
        [FromQuery] string? vendorSearch = null)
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

        // Use Azure Search to get all matching transactions
        var searchQuery = new SearchQueryDto
        {
            SearchText = vendorSearch,
            CouncilId = councilId,
            FiscalYear = fiscalYear,
            Page = 1,
            PageSize = 10000 // Max for export
        };

        var searchResults = await _searchService.SearchTransactionsAsync(searchQuery);

        // Build CSV
        var csv = new StringBuilder();
        csv.AppendLine("Date,Vendor,Amount,Currency,Category,Purpose,Council");

        foreach (var t in searchResults.Results)
        {
            csv.AppendLine($"\"{t.ExtractedDate:yyyy-MM-dd}\",\"{EscapeCsv(t.ExtractedVendor)}\",\"{t.ExtractedAmount}\",\"GBP\",\"{EscapeCsv(t.ExtractedCategory)}\",\"{EscapeCsv(t.ExtractedPurpose)}\",\"{t.CouncilName}\"");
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