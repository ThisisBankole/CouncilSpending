namespace CouncilSpending.Application.Interfaces;

public interface ICouncilSeederService
{
    Task SeedCouncilsAsync(CancellationToken cancellationToken = default);
}