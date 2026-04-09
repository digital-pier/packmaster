using PackMaster.Data;
using PackMaster.Models;
using PackMaster.Services;
using Microsoft.EntityFrameworkCore;

namespace PackMaster.Endpoints;

public static class ContainersEndpoints
{
    public static void MapContainersEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/containers").WithTags("Containers");

        group.MapGet("/rental-trucks", async (AppDbContext db, string? company) =>
        {
            var q = db.RentalTrucks.AsQueryable();
            if (!string.IsNullOrEmpty(company)) q = q.Where(t => t.Company == company.ToLower());
            var trucks = await q.OrderBy(t => t.Company).ThenBy(t => t.VolumeCuFt).ToListAsync();
            return Results.Ok(ApiResponse<List<RentalTruck>>.Ok(trucks));
        });

        group.MapGet("/rental-trucks/{id:guid}", async (Guid id, AppDbContext db) =>
        {
            var truck = await db.RentalTrucks.FindAsync(id);
            return truck == null
                ? Results.NotFound(ApiResponse<RentalTruck>.Fail("Not found"))
                : Results.Ok(ApiResponse<RentalTruck>.Ok(truck));
        });

        group.MapGet("/vehicle-beds", async (AppDbContext db, string? make, string? model) =>
        {
            var q = db.VehicleBeds.AsQueryable();
            if (!string.IsNullOrEmpty(make)) q = q.Where(b => EF.Functions.ILike(b.Make, make));
            if (!string.IsNullOrEmpty(model)) q = q.Where(b => EF.Functions.ILike(b.Model, model));
            var beds = await q.ToListAsync();
            return Results.Ok(ApiResponse<List<VehicleBed>>.Ok(beds));
        });

        group.MapGet("/vehicle-beds/makes", async (AppDbContext db) =>
        {
            var makes = await db.VehicleBeds.Select(b => b.Make).Distinct().OrderBy(m => m).ToListAsync();
            return Results.Ok(ApiResponse<List<string>>.Ok(makes));
        });

        group.MapGet("/vehicle-beds/models", async (AppDbContext db, string make) =>
        {
            var models = await db.VehicleBeds
                .Where(b => EF.Functions.ILike(b.Make, make))
                .Select(b => b.Model)
                .Distinct()
                .OrderBy(m => m)
                .ToListAsync();
            return Results.Ok(ApiResponse<List<string>>.Ok(models));
        });

        group.MapGet("/cargo-vehicles", async (AppDbContext db, string? make, string? model) =>
        {
            var q = db.CargoVehicles.AsQueryable();
            if (!string.IsNullOrEmpty(make)) q = q.Where(v => EF.Functions.ILike(v.Make, make));
            if (!string.IsNullOrEmpty(model)) q = q.Where(v => EF.Functions.ILike(v.Model, model));
            var vehicles = await q.ToListAsync();
            return Results.Ok(ApiResponse<List<CargoVehicle>>.Ok(vehicles));
        });

        group.MapGet("/cargo-vehicles/makes", async (AppDbContext db) =>
        {
            var makes = await db.CargoVehicles.Select(v => v.Make).Distinct().OrderBy(m => m).ToListAsync();
            return Results.Ok(ApiResponse<List<string>>.Ok(makes));
        });

        group.MapGet("/cargo-vehicles/models", async (AppDbContext db, string make) =>
        {
            var models = await db.CargoVehicles
                .Where(v => EF.Functions.ILike(v.Make, make))
                .Select(v => v.Model)
                .Distinct()
                .OrderBy(m => m)
                .ToListAsync();
            return Results.Ok(ApiResponse<List<string>>.Ok(models));
        });
    }
}
