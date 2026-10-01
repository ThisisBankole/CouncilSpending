namespace CouncilSpending.Domain.Entities;

public class PublicBody
{
    public int Id { get; set; }
    

    public string Name { get; set; } = string.Empty;
    
    public string? NormalizedName { get; set; } 

    // Keep Name as published. Verified aliases point directly to a canonical root.
    public int? CanonicalPublicBodyId { get; set; }
    public PublicBody? CanonicalPublicBody { get; set; }
    public string? PreferredName { get; set; }
    public string? NameVerificationSource { get; set; }
    public DateTime? NameVerifiedAt { get; set; }

    public int GetCanonicalId() => CanonicalPublicBodyId ?? Id;
    public string GetDisplayName() => CanonicalPublicBody?.PreferredName
        ?? CanonicalPublicBody?.Name ?? PreferredName ?? Name;
    
  
    public string? OrganizationType { get; set; } 
    public string? Region { get; set; }
    public string? Sector { get; set; }
    
   
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    // Navigation property
    public ICollection<AwardedContract> AwardedContracts { get; set; }
}
