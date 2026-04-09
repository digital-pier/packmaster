using PackMaster.Models;

namespace PackMaster.Data.Seed;

public static class PodsSeed
{
    public static List<RentalTruck> GetContainers() =>
    [
        // PODS
        new() { Company = "pods", SizeLabel = "8ft", CargoLIn = 96, CargoWIn = 84, CargoHIn = 96, VolumeCuFt = 402, MaxLoadLbs = 2500, RecommendedRooms = "Studio / 1BR", DoorType = "single_end" },
        new() { Company = "pods", SizeLabel = "12ft", CargoLIn = 144, CargoWIn = 96, CargoHIn = 96, VolumeCuFt = 689, MaxLoadLbs = 4200, RecommendedRooms = "1-2BR apartment", DoorType = "single_end" },
        new() { Company = "pods", SizeLabel = "16ft", CargoLIn = 192, CargoWIn = 96, CargoHIn = 96, VolumeCuFt = 835, MaxLoadLbs = 4200, RecommendedRooms = "2-3BR home", DoorType = "single_end" },

        // 1-800-PACK-RAT
        new() { Company = "packrat", SizeLabel = "8ft", CargoLIn = 96, CargoWIn = 84, CargoHIn = 96, VolumeCuFt = 385, MaxLoadLbs = 2500, RecommendedRooms = "Studio / 1BR", DoorType = "single_end" },
        new() { Company = "packrat", SizeLabel = "12ft", CargoLIn = 144, CargoWIn = 96, CargoHIn = 96, VolumeCuFt = 620, MaxLoadLbs = 4200, RecommendedRooms = "1-2BR apartment", DoorType = "single_end" },
        new() { Company = "packrat", SizeLabel = "16ft", CargoLIn = 192, CargoWIn = 96, CargoHIn = 96, VolumeCuFt = 803, MaxLoadLbs = 4200, RecommendedRooms = "2-3BR home", DoorType = "single_end" },
    ];
}
