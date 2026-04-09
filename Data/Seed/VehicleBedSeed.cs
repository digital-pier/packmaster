using PackMaster.Models;

namespace PackMaster.Data.Seed;

public static class VehicleBedSeed
{
    public static List<VehicleBed> GetBeds() =>
    [
        new() { Make = "Ford", Model = "F-150", BedLengthLabel = "short", YearStart = 2015, YearEnd = 2024, BedLIn = 67.1m, BedWIn = 65.2m, BedDIn = 21.4m, VolumeCuFt = Math.Round(67.1m * 65.2m * 21.4m / 1728, 1), PayloadLbs = 1985 },
        new() { Make = "Ford", Model = "F-150", BedLengthLabel = "standard", YearStart = 2015, YearEnd = 2024, BedLIn = 78.9m, BedWIn = 65.2m, BedDIn = 21.4m, VolumeCuFt = Math.Round(78.9m * 65.2m * 21.4m / 1728, 1), PayloadLbs = 1985 },
        new() { Make = "Ford", Model = "F-150", BedLengthLabel = "long", YearStart = 2015, YearEnd = 2024, BedLIn = 97.6m, BedWIn = 65.2m, BedDIn = 21.4m, VolumeCuFt = Math.Round(97.6m * 65.2m * 21.4m / 1728, 1), PayloadLbs = 1985 },
        new() { Make = "Chevrolet", Model = "Silverado 1500", BedLengthLabel = "short", YearStart = 2019, YearEnd = 2024, BedLIn = 69.9m, BedWIn = 63.6m, BedDIn = 20.0m, VolumeCuFt = Math.Round(69.9m * 63.6m * 20.0m / 1728, 1), PayloadLbs = 2250 },
        new() { Make = "Chevrolet", Model = "Silverado 1500", BedLengthLabel = "standard", YearStart = 2019, YearEnd = 2024, BedLIn = 79.4m, BedWIn = 63.6m, BedDIn = 20.0m, VolumeCuFt = Math.Round(79.4m * 63.6m * 20.0m / 1728, 1), PayloadLbs = 2250 },
        new() { Make = "RAM", Model = "1500", BedLengthLabel = "short", YearStart = 2019, YearEnd = 2024, BedLIn = 67.4m, BedWIn = 66.4m, BedDIn = 22.1m, VolumeCuFt = Math.Round(67.4m * 66.4m * 22.1m / 1728, 1), PayloadLbs = 2300 },
        new() { Make = "RAM", Model = "1500", BedLengthLabel = "standard", YearStart = 2019, YearEnd = 2024, BedLIn = 76.3m, BedWIn = 66.4m, BedDIn = 22.1m, VolumeCuFt = Math.Round(76.3m * 66.4m * 22.1m / 1728, 1), PayloadLbs = 2300 },
        new() { Make = "Toyota", Model = "Tacoma", BedLengthLabel = "short", YearStart = 2016, YearEnd = 2024, BedLIn = 60.5m, BedWIn = 62.0m, BedDIn = 19.1m, VolumeCuFt = Math.Round(60.5m * 62.0m * 19.1m / 1728, 1), PayloadLbs = 1440 },
        new() { Make = "Toyota", Model = "Tacoma", BedLengthLabel = "long", YearStart = 2016, YearEnd = 2024, BedLIn = 73.7m, BedWIn = 62.0m, BedDIn = 19.1m, VolumeCuFt = Math.Round(73.7m * 62.0m * 19.1m / 1728, 1), PayloadLbs = 1440 },
        new() { Make = "Toyota", Model = "Tundra", BedLengthLabel = "standard", YearStart = 2022, YearEnd = 2024, BedLIn = 78.7m, BedWIn = 66.7m, BedDIn = 22.0m, VolumeCuFt = Math.Round(78.7m * 66.7m * 22.0m / 1728, 1), PayloadLbs = 1940 },
        new() { Make = "GMC", Model = "Sierra 1500", BedLengthLabel = "short", YearStart = 2019, YearEnd = 2024, BedLIn = 69.9m, BedWIn = 63.6m, BedDIn = 20.0m, VolumeCuFt = Math.Round(69.9m * 63.6m * 20.0m / 1728, 1), PayloadLbs = 2240 },
        new() { Make = "GMC", Model = "Sierra 1500", BedLengthLabel = "standard", YearStart = 2019, YearEnd = 2024, BedLIn = 79.4m, BedWIn = 63.6m, BedDIn = 20.0m, VolumeCuFt = Math.Round(79.4m * 63.6m * 20.0m / 1728, 1), PayloadLbs = 2240 },
    ];
}
