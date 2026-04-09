using PackMaster.Data;
using PackMaster.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace PackMaster.Endpoints;

public static class SessionsEndpoints
{
    public static void MapSessionsEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/sessions").WithTags("Sessions");

        group.MapPost("/", async (CreateSessionRequest req, AppDbContext db) =>
        {
            var session = new PackSession
            {
                ContainerType = req.ContainerType,
                ContainerRefId = req.ContainerRefId,
                ContainerName = req.ContainerName,
                ContainerLIn = req.ContainerLIn,
                ContainerWIn = req.ContainerWIn,
                ContainerHIn = req.ContainerHIn,
                ContainerVolCuFt = req.ContainerVolCuFt,
                DoorType = req.DoorType
            };
            db.PackSessions.Add(session);
            await db.SaveChangesAsync();
            return new JsonBytesResult(ApiResponse<SessionDto>.Ok(session.ToDto()), 201);
        });

        group.MapGet("/{id:guid}", async (Guid id, AppDbContext db) =>
        {
            var session = await db.PackSessions
                .Include(s => s.Items)
                .Include(s => s.Plan)
                .FirstOrDefaultAsync(s => s.Id == id);
            return session == null
                ? Results.NotFound(ApiResponse<SessionDto>.Fail("Session not found"))
                : Results.Ok(ApiResponse<SessionDto>.Ok(session.ToDto()));
        });

        group.MapPost("/{id:guid}/items", async (Guid id, AddItemRequest req, AppDbContext db) =>
        {
            var session = await db.PackSessions.FindAsync(id);
            if (session == null) return Results.NotFound(ApiResponse<ItemDto>.Fail("Session not found"));

            var item = new SessionItem
            {
                SessionId = id,
                ItemCatalogId = req.ItemCatalogId,
                DisplayName = req.DisplayName,
                FinalLIn = req.LIn,
                FinalWIn = req.WIn,
                FinalHIn = req.HIn,
                WeightLbs = req.WeightLbs,
                DimensionSource = req.DimensionSource,
                Flags = req.Flags ?? []
            };
            db.SessionItems.Add(item);
            await db.SaveChangesAsync();
            return new JsonBytesResult(ApiResponse<ItemDto>.Ok(item.ToDto()), 201);
        });

        group.MapPut("/{id:guid}/items/{itemId:guid}", async (Guid id, Guid itemId, UpdateItemRequest req, AppDbContext db) =>
        {
            var item = await db.SessionItems.FirstOrDefaultAsync(i => i.Id == itemId && i.SessionId == id);
            if (item == null) return Results.NotFound(ApiResponse<ItemDto>.Fail("Item not found"));

            // Record correction if dimensions changed
            bool changed = item.FinalLIn != req.LIn || item.FinalWIn != req.WIn || item.FinalHIn != req.HIn;
            if (changed)
            {
                decimal origVol = item.FinalLIn * item.FinalWIn * item.FinalHIn;
                decimal newVol = req.LIn * req.WIn * req.HIn;
                decimal deltaPct = origVol > 0 ? Math.Abs((newVol - origVol) / origVol * 100) : 0;

                var parentSession = await db.PackSessions.FindAsync(id);
                db.UserCorrections.Add(new UserCorrection
                {
                    SessionItemId = itemId,
                    ItemCatalogId = item.ItemCatalogId,
                    AiL = item.FinalLIn, AiW = item.FinalWIn, AiH = item.FinalHIn,
                    CorrectedL = req.LIn, CorrectedW = req.WIn, CorrectedH = req.HIn,
                    DeltaPct = deltaPct,
                    ContainerType = parentSession?.ContainerType
                });

                item.WasCorrected = true;
                item.CorrectionDeltaPct = deltaPct;
            }

            item.FinalLIn = req.LIn;
            item.FinalWIn = req.WIn;
            item.FinalHIn = req.HIn;
            if (req.WeightLbs.HasValue) item.WeightLbs = req.WeightLbs;
            if (req.Flags != null) item.Flags = req.Flags;
            if (req.DisplayName != null) item.DisplayName = req.DisplayName;

            await db.SaveChangesAsync();
            return Results.Ok(ApiResponse<ItemDto>.Ok(item.ToDto()));
        });

        group.MapDelete("/{id:guid}/items/{itemId:guid}", async (Guid id, Guid itemId, AppDbContext db) =>
        {
            var item = await db.SessionItems.FirstOrDefaultAsync(i => i.Id == itemId && i.SessionId == id);
            if (item == null) return Results.NotFound(ApiResponse<ItemDto>.Fail("Item not found"));
            db.SessionItems.Remove(item);
            await db.SaveChangesAsync();
            return Results.Ok(ApiResponse<bool>.Ok(true));
        });

        group.MapPost("/{id:guid}/confirm/{itemId:guid}", async (Guid id, Guid itemId, AppDbContext db) =>
        {
            var item = await db.SessionItems.FirstOrDefaultAsync(i => i.Id == itemId && i.SessionId == id);
            if (item == null) return Results.NotFound(ApiResponse<ItemDto>.Fail("Item not found"));

            item.ConfirmedAt = DateTime.UtcNow;

            if (!item.WasCorrected)
            {
                var parentSession = await db.PackSessions.FindAsync(id);
                db.UserCorrections.Add(new UserCorrection
                {
                    SessionItemId = itemId,
                    ItemCatalogId = item.ItemCatalogId,
                    ConfirmedWithoutEdit = true,
                    ContainerType = parentSession?.ContainerType
                });
            }

            await db.SaveChangesAsync();
            return Results.Ok(ApiResponse<ItemDto>.Ok(item.ToDto()));
        });
    }
}

public record CreateSessionRequest(string ContainerType, Guid? ContainerRefId, string? ContainerName, decimal ContainerLIn, decimal ContainerWIn, decimal ContainerHIn, decimal ContainerVolCuFt, string? DoorType = null);
public record AddItemRequest(Guid? ItemCatalogId, string DisplayName, decimal LIn, decimal WIn, decimal HIn, decimal? WeightLbs, string DimensionSource, string[]? Flags);
public record UpdateItemRequest(decimal LIn, decimal WIn, decimal HIn, decimal? WeightLbs, string[]? Flags, string? DisplayName);

/// <summary>Returns a complete (non-chunked) JSON response with explicit Content-Length.</summary>
internal class JsonBytesResult(object data, int statusCode) : IResult
{
    private static readonly JsonSerializerOptions WebOptions = new(JsonSerializerDefaults.Web)
    {
        ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles
    };

    public async Task ExecuteAsync(HttpContext context)
    {
        var bytes = JsonSerializer.SerializeToUtf8Bytes(data, WebOptions);
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json; charset=utf-8";
        context.Response.ContentLength = bytes.Length;
        await context.Response.Body.WriteAsync(bytes);
    }
}
