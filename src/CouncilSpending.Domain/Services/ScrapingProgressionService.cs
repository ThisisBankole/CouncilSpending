

using CouncilSpending.Domain.Entities;
using CouncilSpending.Domain.Enums;

namespace CouncilSpending.Domain.Services;

public class ScrapingProgressionService
{
    private readonly DateTime _earliestDataMonth = new DateTime(2025, 4, 1, 0, 0, 0, DateTimeKind.Utc);

    public ScrapingTarget DetermineNextTarget(Council council, DateTime? latestCoverage, DateTime currentDate)
    {
       
        if (!latestCoverage.HasValue)
        {
            return new ScrapingTarget(
                GetMonthName(_earliestDataMonth.Month),
                _earliestDataMonth.Year,
                true,
                "No existing coverage - starting from earliest data month"
            );
        }


        var nextTarget = CalculateNextPeriod(latestCoverage.Value, council.TemporalPattern);


        if (nextTarget > currentDate)
        {
            return new ScrapingTarget(
                GetMonthName(latestCoverage.Value.Month),
                latestCoverage.Value.Year,
                false,
                $"Already up to date through {GetMonthName(latestCoverage.Value.Month)} {latestCoverage.Value.Year}"
            );
        }

        return new ScrapingTarget(
            GetMonthName(nextTarget.Month),
            nextTarget.Year,
            true,
            $"Next expected period: {GetMonthName(nextTarget.Month)} {nextTarget.Year}"
        );
    }

    private DateTime CalculateNextPeriod(DateTime latestCoverage, TemporalPattern pattern)
    {
        return pattern switch
        {
            TemporalPattern.Monthly => latestCoverage.AddMonths(1),
            TemporalPattern.Quarterly => latestCoverage.AddMonths(3),
            TemporalPattern.RollingCumulative => DateTime.UtcNow,
            _ => latestCoverage.AddMonths(1)
        };
    }

    private string GetMonthName(int month)
    {
        return month switch
        {
            1 => "january",
            2 => "february",
            3 => "march",
            4 => "april",
            5 => "may",
            6 => "june",
            7 => "july",
            8 => "august",
            9 => "september",
            10 => "october",
            11 => "november",
            12 => "december",
            _ => throw new ArgumentException($"Invalid month number: {month}")
        };
    }
}

public record ScrapingTarget(string Month, int Year, bool ShouldScrape, string Reason);