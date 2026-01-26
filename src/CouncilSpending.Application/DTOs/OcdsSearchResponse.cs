using System.Text.Json.Serialization;

namespace CouncilSpending.Application.DTOs;

public class OcdsSearchResponse
{
    [JsonPropertyName("releases")]
    public List<OcdsRelease> Releases { get; set; } = new();
    
    [JsonPropertyName("links")]
    public OcdsLinks Links { get; set; }
}

public class OcdsRelease
{
    [JsonPropertyName("id")]
    public string Id { get; set; }
    
    [JsonPropertyName("ocid")]
    public string Ocid { get; set; }
    
    [JsonPropertyName("date")]
    public string Date { get; set; }
    
    [JsonPropertyName("tag")]
    public List<string> Tag { get; set; }
    
    [JsonPropertyName("parties")]
    public List<OcdsParty> Parties { get; set; }
    
    [JsonPropertyName("awards")]
    public List<OcdsAward> Awards { get; set; }
    
    [JsonPropertyName("tender")]
    public OcdsTender Tender { get; set; }
}

public class OcdsParty
{
    [JsonPropertyName("id")]
    public string Id { get; set; }
    
    [JsonPropertyName("name")]
    public string Name { get; set; }
    
    [JsonPropertyName("roles")]
    public List<string> Roles { get; set; }
}

public class OcdsAward
{
    [JsonPropertyName("id")]
    public string Id { get; set; }
    
    [JsonPropertyName("title")]
    public string Title { get; set; }
    
    [JsonPropertyName("description")]
    public string Description { get; set; }
    
    [JsonPropertyName("status")]
    public string Status { get; set; }
    
    [JsonPropertyName("date")]
    public string Date { get; set; }
    
    [JsonPropertyName("value")]
    public OcdsValue Value { get; set; }
    
    [JsonPropertyName("suppliers")]
    public List<OcdsSupplier> Suppliers { get; set; }
}

public class OcdsValue
{
    [JsonPropertyName("amount")]
    public decimal? Amount { get; set; }
    
    [JsonPropertyName("currency")]
    public string Currency { get; set; }
}

public class OcdsSupplier
{
    [JsonPropertyName("id")]
    public string Id { get; set; }
    
    [JsonPropertyName("name")]
    public string Name { get; set; }
}

public class OcdsTender
{
    [JsonPropertyName("id")]
    public string Id { get; set; }
    
    [JsonPropertyName("title")]
    public string Title { get; set; }
    
    [JsonPropertyName("description")]
    public string Description { get; set; }
    
    [JsonPropertyName("mainProcurementCategory")]
    public string MainProcurementCategory { get; set; }
    
    [JsonPropertyName("value")]
    public OcdsValue Value { get; set; }
}

public class OcdsLinks
{
    [JsonPropertyName("next")]
    public string Next { get; set; }
}