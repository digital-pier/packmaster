using PackMaster.Models;

namespace PackMaster.Data.Seed;

public static class CargoVehicleSeed
{
    public static List<CargoVehicle> GetVehicles() =>
    [
        new() { Make = "Honda", Model = "CR-V", YearStart = 2023, YearEnd = 2024, SeatsUpCuFt = 39.2m, SeatsDownCuFt = 76.5m },
        new() { Make = "Toyota", Model = "RAV4", YearStart = 2023, YearEnd = 2024, SeatsUpCuFt = 37.6m, SeatsDownCuFt = 69.8m },
        new() { Make = "Ford", Model = "Explorer", YearStart = 2023, YearEnd = 2024, SeatsUpCuFt = 18.2m, SeatsDownCuFt = 87.8m },
        new() { Make = "Chevrolet", Model = "Equinox", YearStart = 2023, YearEnd = 2024, SeatsUpCuFt = 29.9m, SeatsDownCuFt = 63.9m },
        new() { Make = "Toyota", Model = "Highlander", YearStart = 2023, YearEnd = 2024, SeatsUpCuFt = 16.0m, SeatsDownCuFt = 84.3m },
        new() { Make = "Ford", Model = "Escape", YearStart = 2023, YearEnd = 2024, SeatsUpCuFt = 37.5m, SeatsDownCuFt = 65.4m },
        new() { Make = "Jeep", Model = "Grand Cherokee", YearStart = 2023, YearEnd = 2024, SeatsUpCuFt = 46.9m, SeatsDownCuFt = 84.0m },
        new() { Make = "Subaru", Model = "Outback", YearStart = 2023, YearEnd = 2024, SeatsUpCuFt = 32.5m, SeatsDownCuFt = 75.7m },
    ];
}
