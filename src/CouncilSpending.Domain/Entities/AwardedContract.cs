namespace CouncilSpending.Domain.Entities;

public class AwardedContract
{
    public int Id { get; set; }
    
   
    public string ExternalId { get; set; } 
    public string? ParentId { get; set; }
    public string? NoticeIdentifier { get; set; }
    
   
    public int PublicBodyId { get; set; }
    public PublicBody PublicBody { get; set; }

    // Raw values from the source notice; never replaced by a canonical display name.
    public string? PublishedBuyerName { get; set; }
    public string? PublishedBuyerId { get; set; }
    
  
    public string Title { get; set; }
    public string? Description { get; set; }
    

    public string? CpvDescription { get; set; } 
    public string? CpvDescriptionExpanded { get; set; } 
    public string? CpvCodes { get; set; } 
    public string? CpvCodesExtended { get; set; } 
    
    
    public DateTime? PublishedDate { get; set; }
    public DateTime? DeadlineDate { get; set; }
    public DateTime? AwardedDate { get; set; }
    public DateTime? ApproachMarketDate { get; set; }
    public DateTime? ContractStart { get; set; } 
    public DateTime? ContractEnd { get; set; } 
    public DateTime? LastNotifiableUpdate { get; set; }
    

    public string AwardedSupplier { get; set; } 
    public decimal AwardedValue { get; set; } 
    
   
    public decimal? ValueLow { get; set; } 
    public decimal? ValueHigh { get; set; } 
    
 
    public string? Postcode { get; set; }
    public string? Coordinates { get; set; }
    public string? Region { get; set; }
    public string? RegionText { get; set; }
    

    public bool IsSubNotice { get; set; }
    public string? NoticeType { get; set; }
    public string NoticeStatus { get; set; } 
    public string? Sector { get; set; }
    
 
    public bool IsSuitableForSme { get; set; }
    public bool IsSuitableForVco { get; set; }
    public bool AwardedToSme { get; set; }
    public bool AwardedToVcse { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
