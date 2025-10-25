using CouncilSpending.Domain.Entities;
using CouncilSpending.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace CouncilSpending.Infrastructure.Persistence;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(SpendingDbContext context)
    {
        // Check if already seeded
        if (await context.Councils.AnyAsync())
        {
            return; // Database already has data
        }

        // Create Salford Council
        var salford = Council.Create(
            slug: "salford",
            displayName: "Salford City Council",
            websiteUrl: "https://www.salford.gov.uk/your-council/finance/council-expenditure-over-500/",
            temporalPattern: TemporalPattern.Monthly,
            fileFormat: FileFormat.Csv,
            accessPattern: AccessPattern.DirectDownload,
            population: 270000
        );

        // Add Salford's schema definitions (all 9 columns from their CSV)
        salford.AddSchema(CouncilSchema.Create(
            councilId: 0,
            columnName: "Authority Name",
            displayName: "Authority",
            columnType: "text"
        ));

        salford.AddSchema(CouncilSchema.Create(
            councilId: 0,
            columnName: "Date of Payment",
            displayName: "Payment Date",
            columnType: "date",
            isDateField: true  // ← Mark as date field
        ));

        salford.AddSchema(CouncilSchema.Create(
            councilId: 0,
            columnName: "DocumentNo",
            displayName: "Document Number",
            columnType: "text"
        ));

        salford.AddSchema(CouncilSchema.Create(
            councilId: 0,
            columnName: "Gross",
            displayName: "Gross Amount",
            columnType: "number"
        ));

        salford.AddSchema(CouncilSchema.Create(
            councilId: 0,
            columnName: "VAT",
            displayName: "VAT",
            columnType: "number"
        ));

        salford.AddSchema(CouncilSchema.Create(
            councilId: 0,
            columnName: "Net",
            displayName: "Net Amount",
            columnType: "number",
            isAmountField: true  // ← Mark as amount field
        ));

        salford.AddSchema(CouncilSchema.Create(
            councilId: 0,
            columnName: "Vendor Name",
            displayName: "Supplier",
            columnType: "text",
            isVendorField: true  // ← Mark as vendor field
        ));

        salford.AddSchema(CouncilSchema.Create(
            councilId: 0,
            columnName: "Service Area",
            displayName: "Department",
            columnType: "text",
            isCategoryField: true  // ← Mark as category field
        ));

        salford.AddSchema(CouncilSchema.Create(
            councilId: 0,
            columnName: "GL Description",
            displayName: "Account Description",
            columnType: "text"
        ));

        // Save to database
        await context.Councils.AddAsync(salford);
        await context.SaveChangesAsync();
    }
}