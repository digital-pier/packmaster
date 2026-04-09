namespace PackMaster.Models;

public class UserCorrection
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid? SessionItemId { get; set; }
    public Guid? ItemCatalogId { get; set; }
    public decimal? AiL { get; set; }
    public decimal? AiW { get; set; }
    public decimal? AiH { get; set; }
    public decimal? CorrectedL { get; set; }
    public decimal? CorrectedW { get; set; }
    public decimal? CorrectedH { get; set; }
    public decimal? DeltaPct { get; set; }
    public bool ConfirmedWithoutEdit { get; set; } = false;
    public string? ContainerType { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
