using CouncilSpending.Domain.Entities;
using CouncilSpending.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CouncilSpending.Infrastructure.Tests.Services;

public class PublicBodyCanonicalNameTests
{
    [Fact]
    public void CanonicalGroupAndAliasQueriesTranslateToPostgres()
    {
        var options = new DbContextOptionsBuilder<SpendingDbContext>()
            .UseNpgsql("Host=localhost;Database=translation_test;Username=test;Password=unused").Options;
        using var context = new SpendingDbContext(options);
        var roots = context.PublicBodies.Where(p => p.Name == "Enfield Council" || p.PreferredName == "Enfield Council")
            .Select(p => p.CanonicalPublicBodyId ?? p.Id);
        var query = context.AwardedContracts.Where(c => roots.Contains(c.PublicBody.CanonicalPublicBodyId ?? c.PublicBodyId))
            .Include(c => c.PublicBody).ThenInclude(p => p.CanonicalPublicBody);
        var sql = query.ToQueryString();
        Assert.Contains("COALESCE", sql);
        Assert.Contains("CanonicalPublicBodyId", sql);
        Assert.Contains("PreferredName", sql);
    }

    [Fact]
    public void CanonicalDropdownQueryTranslatesToPostgres()
    {
        var options = new DbContextOptionsBuilder<SpendingDbContext>()
            .UseNpgsql("Host=localhost;Database=translation_test;Username=test;Password=unused").Options;
        using var context = new SpendingDbContext(options);
        var query = context.PublicBodies.Where(p => p.CanonicalPublicBodyId == null)
            .Select(p => new {
                p.Id, Name = p.PreferredName ?? p.Name,
                Count = context.AwardedContracts.Count(c => (c.PublicBody.CanonicalPublicBodyId ?? c.PublicBodyId) == p.Id)
            });
        var sql = query.ToQueryString();
        Assert.Contains("CanonicalPublicBodyId", sql);
        Assert.Contains("count(*)", sql);
    }

    [Fact]
    public void UnverifiedBodyKeepsItsOwnIdentityAndPublishedName()
    {
        var body = new PublicBody { Id = 7, Name = "Defra group Commercial" };
        Assert.Equal(7, body.GetCanonicalId());
        Assert.Equal("Defra group Commercial", body.GetDisplayName());
    }

    [Fact]
    public void VerifiedAliasUsesRootIdentityWithoutChangingPublishedName()
    {
        var root = new PublicBody { Id = 1, Name = "London Borough of Enfield", PreferredName = "Enfield Council" };
        var alias = new PublicBody { Id = 2, Name = "The London of Borough of Enfield", CanonicalPublicBodyId = 1, CanonicalPublicBody = root };
        Assert.Equal(1, alias.GetCanonicalId());
        Assert.Equal("Enfield Council", alias.GetDisplayName());
        Assert.Equal("The London of Borough of Enfield", alias.Name);
        Assert.Equal("London Borough of Enfield", root.Name);
    }

    [Fact]
    public void PreferredDisplayNameDoesNotReplaceSourceName()
    {
        var body = new PublicBody { Id = 1, Name = "DEFRA", PreferredName = "Department for Environment, Food & Rural Affairs" };
        Assert.Equal("Department for Environment, Food & Rural Affairs", body.GetDisplayName());
        Assert.Equal("DEFRA", body.Name);
    }
}
