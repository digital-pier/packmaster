using System.ComponentModel.DataAnnotations;

namespace PackMaster.Models;

public class ItemCatalog
{
    public Guid Id { get; set; } = Guid.NewGuid();
    [Required] public string CanonicalName { get; set; } = "";
    [Required] public string Category { get; set; } = "";     // appliance,furniture,electronics,box,soft_good,other
    public string? Subcategory { get; set; }
    public int DimensionTier { get; set; } = 4;               // 1=manufacturer,2=category,3=crowd,4=ai
    public decimal? AiL { get; set; }
    public decimal? AiW { get; set; }
    public decimal? AiH { get; set; }
    public decimal? VerifiedL { get; set; }
    public decimal? VerifiedW { get; set; }
    public decimal? VerifiedH { get; set; }
    public decimal? VerifiedWeightLbs { get; set; }
    public decimal? CrowdL { get; set; }
    public decimal? CrowdW { get; set; }
    public decimal? CrowdH { get; set; }
    public int SubmissionCount { get; set; } = 0;
    public int ConfidenceScore { get; set; } = 0;
    public string[]? Aliases { get; set; }
    public string? Brand { get; set; }
    public string? ModelNumber { get; set; }
    public string? Upc { get; set; }
    public string? TypicalFlags { get; set; }                  // JSON string
    public bool IsOrientationLocked { get; set; } = false;
    public decimal? MaxStackWeightLbs { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Derived helper — returns effective dimensions (verified > crowd > ai)
    public (decimal L, decimal W, decimal H) EffectiveDimensions =>
        (VerifiedL ?? CrowdL ?? AiL ?? 0,
         VerifiedW ?? CrowdW ?? AiW ?? 0,
         VerifiedH ?? CrowdH ?? AiH ?? 0);
}
