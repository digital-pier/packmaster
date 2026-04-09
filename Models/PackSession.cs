using System.ComponentModel.DataAnnotations;

namespace PackMaster.Models;

public class PackSession
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid? UserId { get; set; }
    [Required] public string ContainerType { get; set; } = "";  // rental,pickup,cargo,custom
    public Guid? ContainerRefId { get; set; }
    public string? ContainerName { get; set; }
    public decimal ContainerLIn { get; set; }
    public decimal ContainerWIn { get; set; }
    public decimal ContainerHIn { get; set; }
    public decimal ContainerVolCuFt { get; set; }
    public string? DoorType { get; set; }
    public string Status { get; set; } = "building";
    public int? EfficiencyScore { get; set; }
    public string? AiModelVersion { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<SessionItem> Items { get; set; } = [];
    public PackingPlan? Plan { get; set; }
}
