using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CouncilSpending.Domain.Repositories;

namespace CouncilSpending.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/admin/background-job-runs")]
public class BackgroundJobRunsController : ControllerBase
{
    private readonly IBackgroundJobRunRepository _repository;
    private readonly ILogger<BackgroundJobRunsController> _logger;

    public BackgroundJobRunsController(
        IBackgroundJobRunRepository repository,
        ILogger<BackgroundJobRunsController> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetBackgroundJobRuns(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 50) pageSize = 20;

        var runs = await _repository.GetAllAsync(page, pageSize);
        var totalCount = await _repository.GetTotalCountAsync();

        var result = runs.Select(run => new
        {
            id = run.Id,
            startedAt = run.StartedAt,
            completedAt = run.CompletedAt,
            status = run.Status,
            totalCouncils = run.TotalCouncils,
            successfulCouncils = run.SuccessfulCouncils,
            failedCouncils = run.FailedCouncils,
            triggeredBy = run.TriggeredBy,
            duration = run.CompletedAt.HasValue 
                ? (run.CompletedAt.Value - run.StartedAt).TotalSeconds 
                : (double?)null,
            jobs = run.ScrapeJobs.Select(job => new
            {
                id = job.Id,
                councilId = job.CouncilId,
                councilName = job.Council.DisplayName,
                month = job.Month,
                year = job.Year,
                status = job.Status,
                detectionComment = job.DetectionComment,
                startedAt = job.StartedAt,
                completedAt = job.CompletedAt,
                duration = job.CompletedAt.HasValue && job.StartedAt.HasValue
                    ? (job.CompletedAt.Value - job.StartedAt.Value).TotalSeconds
                    : (double?)null,
                fileId = job.FileId,
                errorMessage = job.ErrorMessage
            }).OrderBy(j => j.councilName).ToList()
        });

        return Ok(new
        {
            runs = result,
            pagination = new
            {
                page,
                pageSize,
                totalCount,
                totalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            }
        });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetBackgroundJobRunById(int id)
    {
        var run = await _repository.GetByIdWithJobsAsync(id);

        if (run == null)
        {
            return NotFound(new { message = $"Background job run {id} not found" });
        }

        return Ok(new
        {
            id = run.Id,
            startedAt = run.StartedAt,
            completedAt = run.CompletedAt,
            status = run.Status,
            totalCouncils = run.TotalCouncils,
            successfulCouncils = run.SuccessfulCouncils,
            failedCouncils = run.FailedCouncils,
            triggeredBy = run.TriggeredBy,
            duration = run.CompletedAt.HasValue 
                ? (run.CompletedAt.Value - run.StartedAt).TotalSeconds 
                : (double?)null,
            jobs = run.ScrapeJobs.Select(job => new
            {
                id = job.Id,
                councilId = job.CouncilId,
                councilName = job.Council.DisplayName,
                month = job.Month,
                year = job.Year,
                status = job.Status,
                detectionComment = job.DetectionComment,
                startedAt = job.StartedAt,
                completedAt = job.CompletedAt,
                fileId = job.FileId,
                errorMessage = job.ErrorMessage
            }).OrderBy(j => j.councilName).ToList()
        });
    }
}