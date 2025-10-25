

using CouncilSpending.Domain.Common;

namespace CouncilSpending.Domain.ValueObjects;

public sealed class DateRange : ValueObject
{
    public DateTime Start { get; }
    public DateTime End { get; }

    private DateRange(DateTime start, DateTime end)
    {
        Start = start;
        End = end;
    }

    public static DateRange Create(DateTime start, DateTime end)
    {
        if (end < start)
            throw new ArgumentException("End date must be after start date");

        // Ensure both dates are UTC
        if (start.Kind != DateTimeKind.Utc)
            start = DateTime.SpecifyKind(start, DateTimeKind.Utc);
        
        if (end.Kind != DateTimeKind.Utc)
            end = DateTime.SpecifyKind(end, DateTimeKind.Utc);

        return new DateRange(start, end);
    }

    public static DateRange CreateMonth(int year, int month)
    {
        var start = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
        var end = start.AddMonths(1).AddDays(-1).Date.Add(new TimeSpan(23, 59, 59));
        end = DateTime.SpecifyKind(end, DateTimeKind.Utc);
        return new DateRange(start, end);
    }

    public static DateRange CreateQuarter(int year, int quarter)
    {
        if (quarter < 1 || quarter > 4)
            throw new ArgumentException("Quarter must be between 1 and 4", nameof(quarter));

        var startMonth = (quarter - 1) * 3 + 1;
        var start = new DateTime(year, startMonth, 1, 0, 0, 0, DateTimeKind.Utc);
        var end = start.AddMonths(3).AddDays(-1).Date.Add(new TimeSpan(23, 59, 59));
        end = DateTime.SpecifyKind(end, DateTimeKind.Utc);

        return new DateRange(start, end);
    }

    public bool Contains(DateTime date)
    {
        return date >= Start && date <= End;
    }

    public bool Overlaps(DateRange other)
    {
        return Start <= other.End && End >= other.Start;
    }

    public int DurationInDays => (End - Start).Days + 1;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Start;
        yield return End;
    }

    public override string ToString() => $"{Start:yyyy-MM-dd} to {End:yyyy-MM-dd}";
}