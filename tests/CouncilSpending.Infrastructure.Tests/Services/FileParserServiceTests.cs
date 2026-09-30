using CouncilSpending.Infrastructure.Services;
using FluentAssertions;

namespace CouncilSpending.Infrastructure.Tests.Services;

public class FileParserServiceTests
{
    [Fact]
    public async Task ParseCsvAsync_AllowsSchemaLookupsWithDifferentHeaderCasing()
    {
        var path = Path.Combine(Path.GetTempPath(), $"bexley-{Guid.NewGuid()}.csv");
        await File.WriteAllTextAsync(
            path,
            "PAYMENT DATE,AMOUNT,SUPPLIER,DESCRIPTION\n" +
            "20/08/2026,717.58,A1 SEECURE,HARDWARE STORES\n");

        try
        {
            var parser = new FileParserService();

            var rows = await parser.ParseCsvAsync(path);

            rows.Should().ContainSingle();
            rows[0].GetValueOrDefault("Payment Date").Should().Be("20/08/2026");
            rows[0].GetValueOrDefault("Amount").Should().Be("717.58");
            rows[0].GetValueOrDefault("Supplier").Should().Be("A1 SEECURE");
            rows[0].GetValueOrDefault("description").Should().Be("HARDWARE STORES");
        }
        finally
        {
            File.Delete(path);
        }
    }
}
