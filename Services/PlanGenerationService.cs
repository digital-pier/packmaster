using Anthropic.SDK;
using Anthropic.SDK.Messaging;
using PackMaster.Models;
using System.Text.Json;

namespace PackMaster.Services;

public class PlanGenerationService(IConfiguration config)
{
    private readonly AnthropicClient _client = new(config["ANTHROPIC_API_KEY"] ?? "");

    public async Task<List<PackingStep>> EnrichStepsWithClaudeAsync(
        List<PackingStep> steps,
        PackSession session,
        PackingAlgorithmService.PlacementResult result)
    {
        if (!steps.Any()) return steps;

        string structuredPlan = JsonSerializer.Serialize(steps.Select(s => new
        {
            step = s.StepNumber,
            title = s.Title,
            zone = s.Zone,
            tags = s.Tags,
            current_instruction = s.Instruction
        }), new JsonSerializerOptions { WriteIndented = true });

        string userMessage = $"""
            Container: {session.ContainerName ?? session.ContainerType} ({session.ContainerLIn}" × {session.ContainerWIn}" × {session.ContainerHIn}")
            Total items: {steps.Count}
            Volume usage: {result.VolumePct}%
            Efficiency score: {result.EfficiencyScore}/100

            Structured packing plan:
            {structuredPlan}

            Convert each step into clear, conversational instructions. Return ONLY a JSON array with the same number of objects, each having:
            - step_number (int)
            - title (string, keep concise)
            - instruction (string, 2-4 sentences of detailed guidance)
            - expert_note (string, optional tip — a brief "pro tip" or null)
            - tags (string array, preserve original tags)
            - zone (string, preserve original zone)
            """;

        try
        {
            string doorType = session.DoorType ?? "rear_open";
            string baseSystemPrompt = "You are an expert professional mover with 20 years of experience loading trucks and vehicles. Convert the following structured packing plan into clear, step-by-step instructions a non-expert can follow. For each step: State exactly what to load and where to place it, give specific orientation (upright, on side, face-to-face), include safety warnings for heavy or fragile items, explain the WHY briefly — users trust instructions they understand, flag anything that needs straps, pads, or special handling. Write in plain conversational English. Be specific, not generic. Respond ONLY with a JSON array.";

            if (doorType == "single_end")
            {
                baseSystemPrompt += @"

This is a portable storage container (PODS or similar) loaded from a single roll-up door at one end. Key differences from a truck:

- The user walks INTO the container to load items
- Heavy items go to the BACK WALL first (deepest point)
- The user builds the load working back toward the door
- The container has e-track tie-down slots on both side walls every 4 feet — reference these specifically for securing items
- Weight distribution concern is stability for lifting and transit, not driving balance
- ""Cab wall"" references do not apply — say ""back wall"" instead
- The last items loaded sit near the roll-up door and come off first at the destination

Adjust all directional language accordingly. Reference e-track positions specifically when securing items. Use ""back wall"" not ""cab wall"" throughout.";
            }

            var systemMessages = new List<SystemMessage>
            {
                new SystemMessage(baseSystemPrompt)
            };

            var messages = new List<Message>
            {
                new Message(RoleType.User, userMessage)
            };

            var parameters = new MessageParameters
            {
                Model = "claude-sonnet-4-6",
                MaxTokens = 2000,
                System = systemMessages,
                Messages = messages
            };

            var response = await _client.Messages.GetClaudeMessageAsync(parameters);
            string raw = response.Message.ToString() ?? "";

            // Strip markdown code fences if present
            raw = raw.Trim();
            if (raw.StartsWith("```"))
            {
                var lines = raw.Split('\n').ToList();
                lines.RemoveAt(0);
                if (lines.LastOrDefault()?.TrimStart().StartsWith("```") == true)
                    lines.RemoveAt(lines.Count - 1);
                raw = string.Join("\n", lines);
            }
            raw = raw.Trim();

            var enriched = JsonSerializer.Deserialize<List<JsonElement>>(raw);
            if (enriched == null) return steps;

            return enriched.Select(e => new PackingStep(
                e.GetProperty("step_number").GetInt32(),
                e.GetProperty("title").GetString() ?? "",
                e.GetProperty("instruction").GetString() ?? "",
                e.TryGetProperty("zone", out var z) ? z.GetString() ?? "" : "",
                e.TryGetProperty("tags", out var t) ? t.EnumerateArray().Select(x => x.GetString() ?? "").ToArray() : [],
                e.TryGetProperty("expert_note", out var n) && n.ValueKind != JsonValueKind.Null ? n.GetString() : null
            )).ToList();
        }
        catch
        {
            // If Claude call fails, return original steps
            return steps;
        }
    }
}
