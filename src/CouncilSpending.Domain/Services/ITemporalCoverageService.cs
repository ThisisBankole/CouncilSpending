

using CouncilSpending.Domain.Enums;
using CouncilSpending.Domain.ValueObjects;

namespace CouncilSpending.Domain.Services;

public interface ITemporalCoverageService
{
    DateRange DetermineTemporalCoverage(
        string fileName, 
        TemporalPattern pattern);
    
    DateRange CreateMonthlyRange(int year, int month);
    DateRange CreateQuarterlyRange(int year, int quarter);
    DateRange CreateRollingRange(DateTime startDate, DateTime endDate);
    
    bool IsDateInCoverage(DateTime date, DateRange coverage);
    List<DateRange> SplitIntoMonths(DateRange range);
}