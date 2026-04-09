using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace PackMaster.Models;

public class SessionItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid SessionId { get; set; }
    public Guid? ItemCatalogId { get; set; }
    [Required] public string DisplayName { get; set; } = "";
    public decimal FinalLIn { get; set; }
    public decimal FinalWIn { get; set; }
    public decimal FinalHIn { get; set; }
    public decimal? WeightLbs { get; set; }
    [Required] public string DimensionSource { get; set; } = "";  // manufacturer,category,crowd,ai,manual
    public bool WasCorrected { get; set; } = false;
    public decimal? CorrectionDeltaPct { get; set; }
    public string[] Flags { get; set; } = [];
    public int? PackStepOrder { get; set; }
    public string? PackZone { get; set; }
    public string? PackPosition { get; set; }  // JSON
    public DateTime? ConfirmedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public PackSession? Session { get; set; }
    public ItemCatalog? CatalogItem { get; set; }

    public decimal VolumeCuFt =>
        Math.Round((FinalLIn * FinalWIn * FinalHIn) / 1728m, 2);
}
