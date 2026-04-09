using PackMaster.Models;

namespace PackMaster.Data.Seed;

public static class RentalTruckSeed
{
    public static List<RentalTruck> GetTrucks() =>
    [
        new() { Company = "uhaul", SizeLabel = "10ft", CargoLIn = 119, CargoWIn = 74, CargoHIn = 72, VolumeCuFt = 402, MaxLoadLbs = 2810, RecommendedRooms = "studio or 1-bedroom" },
        new() { Company = "uhaul", SizeLabel = "15ft", CargoLIn = 180, CargoWIn = 92, CargoHIn = 86, VolumeCuFt = 764, MaxLoadLbs = 5690, RecommendedRooms = "2-bedroom" },
        new() { Company = "uhaul", SizeLabel = "20ft", CargoLIn = 234, CargoWIn = 92, CargoHIn = 86, VolumeCuFt = 1016, MaxLoadLbs = 5690, RecommendedRooms = "2-3 bedroom" },
        new() { Company = "uhaul", SizeLabel = "26ft", CargoLIn = 311, CargoWIn = 98, CargoHIn = 96, VolumeCuFt = 1682, MaxLoadLbs = 7500, RecommendedRooms = "3-4 bedroom" },
        new() { Company = "penske", SizeLabel = "12ft", CargoLIn = 144, CargoWIn = 80, CargoHIn = 79, VolumeCuFt = 526, MaxLoadLbs = 3980, RecommendedRooms = "1-2 bedroom" },
        new() { Company = "penske", SizeLabel = "16ft", CargoLIn = 192, CargoWIn = 94, CargoHIn = 85, VolumeCuFt = 852, MaxLoadLbs = 4300, RecommendedRooms = "2-3 bedroom" },
        new() { Company = "penske", SizeLabel = "22ft", CargoLIn = 264, CargoWIn = 96, CargoHIn = 84, VolumeCuFt = 1232, MaxLoadLbs = 6000, RecommendedRooms = "3-4 bedroom" },
        new() { Company = "budget", SizeLabel = "16ft", CargoLIn = 186, CargoWIn = 92, CargoHIn = 82, VolumeCuFt = 815, MaxLoadLbs = 3800, RecommendedRooms = "2-3 bedroom" },
        new() { Company = "budget", SizeLabel = "24ft", CargoLIn = 288, CargoWIn = 96, CargoHIn = 85, VolumeCuFt = 1355, MaxLoadLbs = 6000, RecommendedRooms = "3-4 bedroom" },
    ];
}
