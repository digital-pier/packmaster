using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PackMaster.Models;

public class RentalTruck
{
    public Guid Id { get; set; } = Guid.NewGuid();
    [Required] public string Company { get; set; } = "";      // uhaul, penske, budget
    [Required] public string SizeLabel { get; set; } = "";
    public decimal CargoLIn { get; set; }
    public decimal CargoWIn { get; set; }
    public decimal CargoHIn { get; set; }
    public decimal VolumeCuFt { get; set; }
    public int? MaxLoadLbs { get; set; }
    public string? RecommendedRooms { get; set; }
    public string DoorType { get; set; } = "rear_open";
    // "rear_open" = traditional truck, load from back, full width access
    // "single_end" = PODS/portable container, load from one end only
}

public class VehicleBed
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public int? YearStart { get; set; }
    public int? YearEnd { get; set; }
    [Required] public string Make { get; set; } = "";
    [Required] public string Model { get; set; } = "";
    public string? BedLengthLabel { get; set; }
    public decimal BedLIn { get; set; }
    public decimal BedWIn { get; set; }
    public decimal BedDIn { get; set; }
    public decimal? VolumeCuFt { get; set; }
    public int? PayloadLbs { get; set; }
    public string? Source { get; set; }
}

public class CargoVehicle
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public int? YearStart { get; set; }
    public int? YearEnd { get; set; }
    [Required] public string Make { get; set; } = "";
    [Required] public string Model { get; set; } = "";
    public string? Trim { get; set; }
    public decimal? SeatsUpCuFt { get; set; }
    public decimal? SeatsDownCuFt { get; set; }
    public decimal? CargoLIn { get; set; }
    public decimal? CargoWIn { get; set; }
    public decimal? CargoHIn { get; set; }
}
