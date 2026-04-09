using PackMaster.Data;
using PackMaster.Models;
using Microsoft.EntityFrameworkCore;

namespace PackMaster.Services;

public class ContainerLookupService(AppDbContext db)
{
    public async Task<List<RentalTruck>> GetRentalTrucksAsync(string? company = null)
    {
        var q = db.RentalTrucks.AsQueryable();
        if (!string.IsNullOrEmpty(company)) q = q.Where(t => t.Company == company.ToLower());
        return await q.OrderBy(t => t.Company).ThenBy(t => t.VolumeCuFt).ToListAsync();
    }

    public async Task<List<VehicleBed>> GetVehicleBedsAsync(string? make, string? model)
    {
        var q = db.VehicleBeds.AsQueryable();
        if (!string.IsNullOrEmpty(make)) q = q.Where(b => EF.Functions.ILike(b.Make, make));
        if (!string.IsNullOrEmpty(model)) q = q.Where(b => EF.Functions.ILike(b.Model, model));
        return await q.ToListAsync();
    }

    public async Task<List<CargoVehicle>> GetCargoVehiclesAsync(string? make, string? model)
    {
        var q = db.CargoVehicles.AsQueryable();
        if (!string.IsNullOrEmpty(make)) q = q.Where(v => EF.Functions.ILike(v.Make, make));
        if (!string.IsNullOrEmpty(model)) q = q.Where(v => EF.Functions.ILike(v.Model, model));
        return await q.ToListAsync();
    }
}
