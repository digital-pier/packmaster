using PackMaster.Data;
using PackMaster.Models;
using PackMaster.Services;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PackMaster.Endpoints;

public static class PlansEndpoints
{
    public static void MapPlansEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/sessions").WithTags("Plans");

        group.MapPost("/{id:guid}/generate-plan", async (Guid id, AppDbContext db, PackingAlgorithmService algo, PlanGenerationService planSvc) =>
        {
            var session = await db.PackSessions
                .Include(s => s.Items).ThenInclude(i => i.CatalogItem)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (session == null) return Results.NotFound(ApiResponse<PackingPlan>.Fail("Session not found"));
            if (!session.Items.Any()) return Results.BadRequest(ApiResponse<PackingPlan>.Fail("No items in session"));

            // Remove existing plan if present
            var existing = await db.PackingPlans.FirstOrDefaultAsync(p => p.SessionId == id);
            if (existing != null) db.PackingPlans.Remove(existing);

            // Phase 1-5: Algorithm
            var result = algo.ComputePlacement(session);

            // Phase 6: Claude enrichment
            var enrichedSteps = await planSvc.EnrichStepsWithClaudeAsync(result.Steps, session, result);

            var plan = new PackingPlan
            {
                SessionId = id,
                Steps = JsonSerializer.Serialize(enrichedSteps, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }),
                EfficiencyScore = result.EfficiencyScore,
                VolumeUsedCuFt = result.VolumeUsedCuFt,
                VolumePct = result.VolumePct,
                SafetyScore = result.SafetyScore,
                BalanceWarning = result.BalanceWarning,
                Warnings = [.. result.Warnings]
            };

            session.Status = "planned";
            session.EfficiencyScore = result.EfficiencyScore;
            session.AiModelVersion = "claude-sonnet-4-20250514";

            db.PackingPlans.Add(plan);
            await db.SaveChangesAsync();

            return Results.Ok(ApiResponse<PlanDto>.Ok(plan.ToDto()));
        });

        group.MapGet("/{id:guid}/plan", async (Guid id, AppDbContext db) =>
        {
            var plan = await db.PackingPlans.FirstOrDefaultAsync(p => p.SessionId == id);
            return plan == null
                ? Results.NotFound(ApiResponse<PlanDto>.Fail("No plan generated yet"))
                : Results.Ok(ApiResponse<PlanDto>.Ok(plan.ToDto()));
        });
    }
}
