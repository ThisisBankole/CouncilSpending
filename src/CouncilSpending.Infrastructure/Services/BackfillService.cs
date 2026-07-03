using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using CouncilSpending.Application.Commands.ProcessScrapedFile;
using CouncilSpending.Application.Commands.ScrapeCouncil;
using CouncilSpending.Domain.Entities;
using CouncilSpending.Domain.Enums;
using CouncilSpending.Domain.Repositories;
using CouncilSpending.Domain.Services;

namespace CouncilSpending.Infrastructure.Services;

/// <summary>
/// Drives the existing scraping progression (which starts at April 2025 when a
/// council has no coverage) in a loop until each council is caught up, instead
/// of the one-period-per-night pace of ScraperBackgroundService. Used to
/// rebuild history after the Azure data loss. Registered as a singleton; one
/// run at a time.
/// </summary>
public class BackfillService
{
    private const int MaxPeriodsPerCouncil = 20;
    private const int MaxFailuresPerCouncil = 6;

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<BackfillService> _logger;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private BackfillStatus? _status;

    public BackfillService(IServiceScopeFactory scopeFactory, ILogger<BackfillService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public BackfillStatus? Status => _status;

    /// <summary>Starts a run in the background. Returns false if one is already in progress.</summary>
    public bool TryStart(IReadOnlyList<string>? councilSlugs, int politenessDelaySeconds, out string? rejectionReason)
    {
        if (!_gate.Wait(0))
        {
            rejectionReason = "A backfill run is already in progress";
            return false;
        }

        rejectionReason = null;
        _ = Task.Run(() => RunAsync(councilSlugs, Math.Max(1, politenessDelaySeconds)));
        return true;
    }

    private async Task RunAsync(IReadOnlyList<string>? councilSlugs, int delaySeconds)
    {
        try
        {
            List<Council> councils;
            int runId;
            using (var scope = _scopeFactory.CreateScope())
            {
                var councilRepository = scope.ServiceProvider.GetRequiredService<ICouncilRepository>();
                councils = (await councilRepository.GetAllAsync()).ToList();
                if (councilSlugs is { Count: > 0 })
                {
                    var wanted = councilSlugs.Select(s => s.ToLowerInvariant()).ToHashSet();
                    councils = councils.Where(c => wanted.Contains(c.Slug)).ToList();
                }

                var runRepository = scope.ServiceProvider.GetRequiredService<IBackgroundJobRunRepository>();
                runId = await runRepository.AddAsync(BackgroundJobRun.Create("backfill"));
            }

            var status = new BackfillStatus(runId, DateTime.UtcNow, councils.Count);
            _status = status;

            _logger.LogInformation(
                "Backfill run {RunId} started for {Count} councils", runId, councils.Count);

            foreach (var council in councils)
            {
                status.CurrentCouncil = council.Slug;
                var outcome = await BackfillCouncilAsync(council, runId, delaySeconds);
                status.CouncilResults[council.Slug] = outcome;
                if (outcome.Failed > 0) status.CouncilsWithFailures++;
                status.CouncilsDone++;
            }

            using (var scope = _scopeFactory.CreateScope())
            {
                var runRepository = scope.ServiceProvider.GetRequiredService<IBackgroundJobRunRepository>();
                var run = await runRepository.GetByIdAsync(runId);
                if (run != null)
                {
                    run.Complete(councils.Count, councils.Count - status.CouncilsWithFailures, status.CouncilsWithFailures);
                    await runRepository.UpdateAsync(run);
                }
            }

            status.CurrentCouncil = null;
            status.CompletedAt = DateTime.UtcNow;
            _logger.LogInformation(
                "Backfill run {RunId} finished: {Done} councils, {Failures} with failures",
                runId, status.CouncilsDone, status.CouncilsWithFailures);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Backfill run crashed");
            if (_status != null) _status.CompletedAt = DateTime.UtcNow;
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task<CouncilBackfillOutcome> BackfillCouncilAsync(Council council, int runId, int delaySeconds)
    {
        var outcome = new CouncilBackfillOutcome();
        // After a failed period, skip past the gap instead of stopping the
        // council: one missing month/quarter on a council site shouldn't block
        // everything after it. The cursor overrides progression until the next
        // success, then coverage leads again.
        DateTime? gapCursor = null;
        var failuresTotal = 0;

        for (var i = 0; i < MaxPeriodsPerCouncil; i++)
        {
            using var scope = _scopeFactory.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
            var scrapeJobRepository = scope.ServiceProvider.GetRequiredService<IScrapeJobRepository>();
            var scrapedFileRepository = scope.ServiceProvider.GetRequiredService<IScrapedFileRepository>();
            var progression = scope.ServiceProvider.GetRequiredService<ScrapingProgressionService>();

            var latestCoverage = await scrapedFileRepository.GetLatestCoverageEndAsync(council.Id);

            // RollingCumulative progression jumps straight to "now", which is right
            // for the nightly job but skips history. For backfill, walk it month by
            // month like a monthly council (each scrape splits one month out of the
            // cumulative file).
            ScrapingTarget target;
            if (gapCursor.HasValue)
            {
                target = gapCursor.Value <= DateTime.UtcNow
                    ? new ScrapingTarget(MonthName(gapCursor.Value.Month), gapCursor.Value.Year, true, "Skipping past failed period")
                    : new ScrapingTarget(MonthName(gapCursor.Value.Month), gapCursor.Value.Year, false, "Caught up");
            }
            else if (council.TemporalPattern == TemporalPattern.RollingCumulative)
            {
                target = NextMonthlyTarget(latestCoverage);
            }
            else
            {
                target = progression.DetermineNextTarget(council, latestCoverage, DateTime.UtcNow);
            }

            if (!target.ShouldScrape)
            {
                outcome.CaughtUp = true;
                break;
            }

            var job = ScrapeJob.Create(council.Id, target.Month, target.Year, "backfill");
            job.SetBackgroundJobRun(runId);
            await scrapeJobRepository.AddAsync(job);
            job.Start();
            await scrapeJobRepository.UpdateAsync(job);

            var periodFailed = false;
            try
            {
                var scrapeResult = await mediator.Send(new ScrapeCouncilCommand
                {
                    CouncilSlug = council.Slug,
                    Month = target.Month,
                    Year = target.Year
                });

                if (scrapeResult.Success && scrapeResult.ScrapedFileId > 0)
                {
                    var processResult = await mediator.Send(
                        new ProcessScrapedFileCommand(scrapeResult.ScrapedFileId));

                    job.Complete(scrapeResult.ScrapedFileId);
                    await scrapeJobRepository.UpdateAsync(job);

                    gapCursor = null; // coverage advanced; progression leads again

                    if (processResult.Success)
                    {
                        outcome.Succeeded++;
                        _logger.LogInformation(
                            "[backfill] {Council}: {Month} {Year} done",
                            council.Slug, target.Month, target.Year);
                    }
                    else
                    {
                        // File landed (coverage advances) but parsing failed - fixable via admin UI
                        outcome.Failed++;
                        outcome.Failures.Add($"{target.Month} {target.Year}: parse failed");
                    }
                }
                else
                {
                    job.Fail(scrapeResult.Message ?? "Scrape returned no file");
                    await scrapeJobRepository.UpdateAsync(job);
                    outcome.Failed++;
                    outcome.Failures.Add($"{target.Month} {target.Year}: {scrapeResult.Message ?? "no file"}");
                    failuresTotal++;
                    periodFailed = true;
                    gapCursor = SkipPastFailure(council, target);
                }
            }
            catch (Exception ex)
            {
                job.Fail(ex.Message);
                await scrapeJobRepository.UpdateAsync(job);
                outcome.Failed++;
                outcome.Failures.Add($"{target.Month} {target.Year}: {ex.Message}");
                failuresTotal++;
                periodFailed = true;
                gapCursor = SkipPastFailure(council, target);
                _logger.LogError(ex,
                    "[backfill] {Council}: {Month} {Year} threw", council.Slug, target.Month, target.Year);
            }

            if (periodFailed && gapCursor == null)
            {
                // Rolling-cumulative: retrying the same file is pointless
                _logger.LogWarning(
                    "[backfill] {Council}: stopping at {Month} {Year}",
                    council.Slug, target.Month, target.Year);
                break;
            }

            if (failuresTotal >= MaxFailuresPerCouncil)
            {
                _logger.LogWarning(
                    "[backfill] {Council}: stopping after {Failures} failed periods",
                    council.Slug, failuresTotal);
                break;
            }

            if (periodFailed && gapCursor.HasValue)
            {
                _logger.LogWarning(
                    "[backfill] {Council}: skipping past {Month} {Year} to {Next:MMMM yyyy}",
                    council.Slug, target.Month, target.Year, gapCursor.Value);
            }

            await Task.Delay(TimeSpan.FromSeconds(delaySeconds));
        }

        return outcome;
    }

    /// <summary>Next period to try after a failed one (null ends the walk).</summary>
    private static DateTime? SkipPastFailure(Council council, ScrapingTarget failed)
    {
        // A rolling-cumulative council re-downloads the same file each period;
        // if a month is absent from it, later months won't be there either.
        if (council.TemporalPattern == TemporalPattern.RollingCumulative) return null;

        var step = council.TemporalPattern == TemporalPattern.Quarterly ? 3 : 1;
        return new DateTime(failed.Year, MonthNumber(failed.Month), 1, 0, 0, 0, DateTimeKind.Utc).AddMonths(step);
    }

    private static int MonthNumber(string month) =>
        Array.IndexOf(
            new[] { "january", "february", "march", "april", "may", "june", "july", "august", "september", "october", "november", "december" },
            month.ToLowerInvariant()) + 1;

    private static ScrapingTarget NextMonthlyTarget(DateTime? latestCoverage)
    {
        var next = latestCoverage.HasValue
            ? new DateTime(latestCoverage.Value.Year, latestCoverage.Value.Month, 1, 0, 0, 0, DateTimeKind.Utc).AddMonths(1)
            : new DateTime(2025, 4, 1, 0, 0, 0, DateTimeKind.Utc);

        return next <= DateTime.UtcNow
            ? new ScrapingTarget(MonthName(next.Month), next.Year, true, "Backfill monthly walk")
            : new ScrapingTarget(MonthName(next.Month), next.Year, false, "Caught up");
    }

    private static string MonthName(int month) => month switch
    {
        1 => "january", 2 => "february", 3 => "march", 4 => "april",
        5 => "may", 6 => "june", 7 => "july", 8 => "august",
        9 => "september", 10 => "october", 11 => "november", 12 => "december",
        _ => throw new ArgumentException($"Invalid month number: {month}")
    };
}

public class BackfillStatus
{
    public BackfillStatus(int runId, DateTime startedAt, int totalCouncils)
    {
        RunId = runId;
        StartedAt = startedAt;
        TotalCouncils = totalCouncils;
    }

    public int RunId { get; }
    public DateTime StartedAt { get; }
    public DateTime? CompletedAt { get; set; }
    public int TotalCouncils { get; }
    public int CouncilsDone { get; set; }
    public int CouncilsWithFailures { get; set; }
    public string? CurrentCouncil { get; set; }
    public Dictionary<string, CouncilBackfillOutcome> CouncilResults { get; } = new();
}

public class CouncilBackfillOutcome
{
    public int Succeeded { get; set; }
    public int Failed { get; set; }
    public bool CaughtUp { get; set; }
    public List<string> Failures { get; } = new();
}
