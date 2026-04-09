using System.ComponentModel.DataAnnotations;

namespace PackMaster.Models;

public class PackingPlan
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid SessionId { get; set; }
    [Required] public string Steps { get; set; } = "[]";  // JSON
    public int? EfficiencyScore { get; set; }
    public decimal? VolumeUsedCuFt { get; set; }
    public int? VolumePct { get; set; }
    public int? SafetyScore { get; set; }
    public bool BalanceWarning { get; set; } = false;
    public string[] Warnings { get; set; } = [];
    public string AlgorithmVersion { get; set; } = "1.0";
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;

    public PackSession? Session { get; set; }
}

public record PackingStep(
    int StepNumber,
    string Title,
    string Instruction,
    string Zone,
    string[] Tags,
    string? ExpertNote
);
