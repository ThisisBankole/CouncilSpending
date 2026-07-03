using CouncilSpending.Application.Commands.ProcessScrapedFile;
using CouncilSpending.Infrastructure;
using CouncilSpending.Infrastructure.Persistence;
using CouncilSpending.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using CouncilSpending.Api.Extensions;
using CouncilSpending.Application.Interfaces;


var builder = WebApplication.CreateBuilder(args);


builder.Host.AddSeqLogging();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddBackgroundServices();

builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(ProcessScrapedFileCommand).Assembly));



builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(
            "http://localhost:3001",
            "http://localhost:3000",
            "https://www.councillistener.uk",
            "https://councillistener.uk",
            "https://www.publiclistener.uk",
            "https://publiclistener.uk",
            "https://westeros.councillistener.uk"
        )
        .AllowAnyMethod()
        .AllowAnyHeader()
        .AllowCredentials();
    });
});


builder.Services.AddClerkAuthentication(builder.Configuration);

var app = builder.Build();




using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    try
    {
        var context = services.GetRequiredService<SpendingDbContext>();


        await context.Database.MigrateAsync();


        await DatabaseSeeder.SeedAsync(context);

        app.Logger.LogInformation("Database seeded successfully");

        var councilSeeder = services.GetRequiredService<ICouncilSeederService>();
        await councilSeeder.SeedCouncilsAsync();

        app.Logger.LogInformation("Council seeding completed successfully");
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "An error occurred while seeding the database");
        throw;
    }
}

// Search is served directly from Postgres; no external index to initialize.

// Local/dev escape hatch: start a backfill without needing an authorized
// admin session (endpoints require Clerk auth). Set Backfill:RunOnStartup=true.
if (app.Configuration.GetValue<bool>("Backfill:RunOnStartup"))
{
    var backfill = app.Services.GetRequiredService<CouncilSpending.Infrastructure.Services.BackfillService>();
    var councilsCsv = app.Configuration["Backfill:Councils"];
    var councilFilter = string.IsNullOrWhiteSpace(councilsCsv)
        ? null
        : councilsCsv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
    var delay = app.Configuration.GetValue("Backfill:DelaySeconds", 4);
    if (backfill.TryStart(councilFilter, delay, out _))
    {
        app.Logger.LogInformation("Backfill started on startup (councils: {Councils})", councilsCsv ?? "all");
    }
}


app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("AllowFrontend");

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();


app.Run("http://0.0.0.0:80");