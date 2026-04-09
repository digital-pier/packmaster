namespace PackMaster.Models;

public class SessionDto
{
    public Guid Id { get; set; }
    public Guid? UserId { get; set; }
    public string ContainerType { get; set; } = "";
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
    public DateTime CreatedAt { get; set; }

    public List<ItemDto> Items { get; set; } = [];
    public PlanDto? Plan { get; set; }
}

public class ItemDto
{
    public Guid Id { get; set; }
    public Guid SessionId { get; set; }
    public Guid? ItemCatalogId { get; set; }
    public string DisplayName { get; set; } = "";
    public decimal FinalLIn { get; set; }
    public decimal FinalWIn { get; set; }
    public decimal FinalHIn { get; set; }
    public decimal? WeightLbs { get; set; }
    public string DimensionSource { get; set; } = "";
    public bool WasCorrected { get; set; }
    public decimal? CorrectionDeltaPct { get; set; }
    public string[] Flags { get; set; } = [];
    public int? PackStepOrder { get; set; }
    public string? PackZone { get; set; }
    public string? PackPosition { get; set; }
    public DateTime? ConfirmedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public decimal VolumeCuFt { get; set; }
}

public class PlanDto
{
    public Guid Id { get; set; }
    public Guid SessionId { get; set; }
    public string Steps { get; set; } = "[]";
    public int? EfficiencyScore { get; set; }
    public decimal? VolumeUsedCuFt { get; set; }
    public int? VolumePct { get; set; }
    public int? SafetyScore { get; set; }
    public bool BalanceWarning { get; set; }
    public string[] Warnings { get; set; } = [];
    public string AlgorithmVersion { get; set; } = "1.0";
    public DateTime GeneratedAt { get; set; }
}

public static class DtoMappings
{
    public static SessionDto ToDto(this PackSession s) => new()
    {
        Id = s.Id,
        UserId = s.UserId,
        ContainerType = s.ContainerType,
        ContainerRefId = s.ContainerRefId,
        ContainerName = s.ContainerName,
        ContainerLIn = s.ContainerLIn,
        ContainerWIn = s.ContainerWIn,
        ContainerHIn = s.ContainerHIn,
        ContainerVolCuFt = s.ContainerVolCuFt,
        DoorType = s.DoorType,
        Status = s.Status,
        EfficiencyScore = s.EfficiencyScore,
        AiModelVersion = s.AiModelVersion,
        CreatedAt = s.CreatedAt,
        Items = s.Items.Select(i => i.ToDto()).ToList(),
        Plan = s.Plan?.ToDto()
    };

    public static ItemDto ToDto(this SessionItem i) => new()
    {
        Id = i.Id,
        SessionId = i.SessionId,
        ItemCatalogId = i.ItemCatalogId,
        DisplayName = i.DisplayName,
        FinalLIn = i.FinalLIn,
        FinalWIn = i.FinalWIn,
        FinalHIn = i.FinalHIn,
        WeightLbs = i.WeightLbs,
        DimensionSource = i.DimensionSource,
        WasCorrected = i.WasCorrected,
        CorrectionDeltaPct = i.CorrectionDeltaPct,
        Flags = i.Flags,
        PackStepOrder = i.PackStepOrder,
        PackZone = i.PackZone,
        PackPosition = i.PackPosition,
        ConfirmedAt = i.ConfirmedAt,
        CreatedAt = i.CreatedAt,
        VolumeCuFt = i.VolumeCuFt
    };

    public static PlanDto ToDto(this PackingPlan p) => new()
    {
        Id = p.Id,
        SessionId = p.SessionId,
        Steps = p.Steps,
        EfficiencyScore = p.EfficiencyScore,
        VolumeUsedCuFt = p.VolumeUsedCuFt,
        VolumePct = p.VolumePct,
        SafetyScore = p.SafetyScore,
        BalanceWarning = p.BalanceWarning,
        Warnings = p.Warnings,
        AlgorithmVersion = p.AlgorithmVersion,
        GeneratedAt = p.GeneratedAt
    };
}
