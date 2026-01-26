namespace CouncilSpending.Domain.Entities;

public class PublicBody
{
    public int Id { get; set; }
    

    public string Name { get; set; } = string.Empty;
    
    public string? NormalizedName { get; set; } 
    
  
    public string? OrganizationType { get; set; } 
    public string? Region { get; set; }
    public string? Sector { get; set; }
    
   
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    // Navigation property
    public ICollection<AwardedContract> AwardedContracts { get; set; }
}