using PackMaster.Data;
using PackMaster.Models;
using PackMaster.Services;
using Microsoft.EntityFrameworkCore;

namespace PackMaster.Endpoints;

public static class ItemsEndpoints
{
    public static void MapItemsEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/items").WithTags("Items");

        group.MapGet("/catalog/search", async (AppDbContext db, string? q) =>
        {
            var query = db.ItemCatalog.AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(i =>
                    EF.Functions.ILike(i.CanonicalName, $"%{q}%") ||
                    (i.Brand != null && EF.Functions.ILike(i.Brand, $"%{q}%")) ||
                    (i.ModelNumber != null && EF.Functions.ILike(i.ModelNumber, $"%{q}%")) ||
                    EF.Functions.ILike(i.Category, $"%{q}%"));
            var items = await query.OrderBy(i => i.Category).ThenBy(i => i.CanonicalName).Take(50).ToListAsync();
            return Results.Ok(ApiResponse<List<ItemCatalog>>.Ok(items));
        });

        group.MapGet("/catalog/categories", async (AppDbContext db) =>
        {
            var categories = await db.ItemCatalog.Select(i => i.Category).Distinct().OrderBy(c => c).ToListAsync();
            return Results.Ok(ApiResponse<List<string>>.Ok(categories));
        });

        group.MapGet("/catalog/by-category/{category}", async (string category, AppDbContext db) =>
        {
            var items = await db.ItemCatalog
                .Where(i => EF.Functions.ILike(i.Category, category))
                .OrderBy(i => i.CanonicalName)
                .ToListAsync();
            return Results.Ok(ApiResponse<List<ItemCatalog>>.Ok(items));
        });

        group.MapGet("/catalog/{id:guid}", async (Guid id, AppDbContext db) =>
        {
            var item = await db.ItemCatalog.FindAsync(id);
            return item == null
                ? Results.NotFound(ApiResponse<ItemCatalog>.Fail("Not found"))
                : Results.Ok(ApiResponse<ItemCatalog>.Ok(item));
        });

        group.MapPost("/identify", async (IdentifyRequest req, ItemIdentificationService svc) =>
        {
            var identified = await svc.IdentifyFromImageAsync(req.Base64Image);
            return Results.Ok(ApiResponse<List<IdentifiedItem>>.Ok(identified));
        });

        group.MapGet("/catalog/barcode", async (AppDbContext db, string upc) =>
        {
            var item = await db.ItemCatalog.FirstOrDefaultAsync(i => i.Upc == upc);
            return item == null
                ? Results.NotFound(ApiResponse<ItemCatalog>.Fail("UPC not found"))
                : Results.Ok(ApiResponse<ItemCatalog>.Ok(item));
        });
    }
}

public record IdentifyRequest(string Base64Image);
