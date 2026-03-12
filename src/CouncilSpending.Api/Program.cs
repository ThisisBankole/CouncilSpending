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

using (var scope = app.Services.CreateScope())
{
    var searchService = scope.ServiceProvider.GetRequiredService<ISearchService>();
    if (searchService is AzureSearchService azureSearchService)
    {
        await azureSearchService.EnsureIndexExistsAsync();
    }
}

using (var scope = app.Services.CreateScope())
{
    var contractSearchService = scope.ServiceProvider.GetRequiredService<IContractSearchService>();
    await contractSearchService.EnsureIndexExistsAsync();
}


app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("AllowFrontend");

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();


app.Run("http://0.0.0.0:5142");