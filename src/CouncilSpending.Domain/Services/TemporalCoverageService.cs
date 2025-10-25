

using System.Text.RegularExpressions;
using CouncilSpending.Domain.Enums;
using CouncilSpending.Domain.ValueObjects;

namespace CouncilSpending.Domain.Services;

public class TemporalCoverageService : ITemporalCoverageService
{
    public DateRange DetermineTemporalCoverage(string fileName, TemporalPattern pattern)
    {
        return pattern switch
        {
            TemporalPattern.Monthly => ExtractMonthlyFromFileName(fileName),
            TemporalPattern.Quarterly => ExtractQuarterlyFromFileName(fileName),
            TemporalPattern.RollingCumulative => ExtractRollingFromFileName(fileName),
            _ => throw new ArgumentException($"Unknown temporal pattern: {pattern}")
        };
    }

    public DateRange CreateMonthlyRange(int year, int month)
    {
        return DateRange.CreateMonth(year, month);
    }

    public DateRange CreateQuarterlyRange(int year, int quarter)
    {
        return DateRange.CreateQuarter(year, quarter);
    }

    public DateRange CreateRollingRange(DateTime startDate, DateTime endDate)
    {
        return DateRange.Create(startDate, endDate);
    }

    public bool IsDateInCoverage(DateTime date, DateRange coverage)
    {
        return coverage.Contains(date);
    }

    public List<DateRange> SplitIntoMonths(DateRange range)
    {
        var months = new List<DateRange>();
        var current = new DateTime(range.Start.Year, range.Start.Month, 1);
        
        while (current <= range.End)
        {
            months.Add(DateRange.CreateMonth(current.Year, current.Month));
            current = current.AddMonths(1);
        }

        return months;
    }

    private DateRange ExtractMonthlyFromFileName(string fileName)
    {
        // Match patterns like: 2025-09, 2025_09, september-2025, sept-25, etc.
        var yearMonthMatch = Regex.Match(fileName, @"(\d{4})[-_](\d{1,2})");
        if (yearMonthMatch.Success)
        {
            var year = int.Parse(yearMonthMatch.Groups[1].Value);
            var month = int.Parse(yearMonthMatch.Groups[2].Value);
            return DateRange.CreateMonth(year, month);
        }

        throw new ArgumentException($"Cannot extract month from filename: {fileName}");
    }

    private DateRange ExtractQuarterlyFromFileName(string fileName)
    {
        // Match patterns like: q2-2025, Q2_2025, quarter-2-2025, etc.
        var quarterMatch = Regex.Match(fileName, @"q(\d)[-_]?(\d{4})", RegexOptions.IgnoreCase);
        if (quarterMatch.Success)
        {
            var quarter = int.Parse(quarterMatch.Groups[1].Value);
            var year = int.Parse(quarterMatch.Groups[2].Value);
            return DateRange.CreateQuarter(year, quarter);
        }

        throw new ArgumentException($"Cannot extract quarter from filename: {fileName}");
    }

    private DateRange ExtractRollingFromFileName(string fileName)
    {
        // Match patterns like: april-september-2025, 2025-04-to-09, etc.
        var rangeMatch = Regex.Match(fileName, @"(\d{4})[-_](\d{1,2})[-_]to[-_](\d{1,2})");
        if (rangeMatch.Success)
        {
            var year = int.Parse(rangeMatch.Groups[1].Value);
            var startMonth = int.Parse(rangeMatch.Groups[2].Value);
            var endMonth = int.Parse(rangeMatch.Groups[3].Value);
            
            var start = new DateTime(year, startMonth, 1);
            var end = new DateTime(year, endMonth, 
                DateTime.DaysInMonth(year, endMonth));
            
            return DateRange.Create(start, end);
        }

        throw new ArgumentException($"Cannot extract rolling range from filename: {fileName}");
    }
}