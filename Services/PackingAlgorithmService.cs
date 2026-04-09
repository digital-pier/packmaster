using PackMaster.Models;

namespace PackMaster.Services;

public class PackingAlgorithmService
{
    public record PlacementResult(
        List<PackingStep> Steps,
        int EfficiencyScore,
        decimal VolumeUsedCuFt,
        int VolumePct,
        int SafetyScore,
        bool BalanceWarning,
        List<string> Warnings
    );

    public PlacementResult ComputePlacement(PackSession session)
    {
        var items = session.Items.ToList();
        var warnings = new List<string>();
        string doorType = session.DoorType ?? "rear_open";
        bool isSingleEnd = doorType == "single_end";

        // Phase 1: Sort & classify
        var classified = items.Select(item =>
        {
            var flags = item.Flags;
            bool isHeavy = flags.Contains("heavy") || (item.WeightLbs ?? 0) > 100;
            bool isFragile = flags.Contains("fragile");
            bool isOrientationLocked = flags.Contains("upright");
            int weightClass = isHeavy ? 3 : ((item.WeightLbs ?? 0) > 30 ? 2 : 1);
            decimal volCuFt = item.VolumeCuFt;
            double priorityScore = (double)(volCuFt * 0.6m) + (weightClass * 0.4);
            return (item, isHeavy, isFragile, isOrientationLocked, weightClass, priorityScore);
        })
        .OrderByDescending(x => x.priorityScore)
        .ToList();

        // Phase 2: Zone assignment — branch on door_type
        var zonesAssigned = classified.Select((x, idx) =>
        {
            string zone = isSingleEnd
                ? AssignZoneSingleEnd(x.item, x.isHeavy, x.isOrientationLocked, idx, classified.Count)
                : AssignZoneRearOpen(x.item, x.isHeavy, x.isOrientationLocked, idx, classified.Count);

            return (x.item, x.isHeavy, x.isFragile, zone, x.priorityScore);
        })
        .OrderBy(x => x.zone)
        .ThenByDescending(x => x.priorityScore)
        .ToList();

        // Phase 3-4: Placement scoring + constraint validation
        var steps = new List<PackingStep>();
        decimal totalVolUsed = 0;
        decimal containerVol = session.ContainerVolCuFt;
        int safetyIssues = 0;

        // Track if a fragile item was placed — heavy items after are flagged
        bool fragileOnFloor = false;

        for (int i = 0; i < zonesAssigned.Count; i++)
        {
            var (item, isHeavy, isFragile, zone, _) = zonesAssigned[i];
            bool heavyOnFragile = isHeavy && fragileOnFloor;
            if (heavyOnFragile) safetyIssues++;
            if (isFragile) fragileOnFloor = true;

            totalVolUsed += item.VolumeCuFt;

            // Assign step order back to item
            item.PackStepOrder = i + 1;
            item.PackZone = zone;

            var tags = new List<string>();
            if (isHeavy) tags.Add("Heavy");
            if (isFragile) tags.Add("Fragile");
            if (item.Flags.Contains("upright")) tags.Add("Upright");

            var zoneLabel = isSingleEnd
                ? zone switch
                {
                    "A" => "Zone A — Back wall (load first, deepest)",
                    "B" => "Zone B — Side walls (e-track, vertical)",
                    "C" => "Zone C — Center floor (back to front)",
                    "D" => "Zone D — Stacked (back to front)",
                    "E" => "Zone E — Near door (load last)",
                    _ => zone
                }
                : zone switch
                {
                    "A" => "Zone A — Cab wall (load first)",
                    "B" => "Zone B — Along walls (vertical)",
                    "C" => "Zone C — Floor center",
                    "D" => "Zone D — Stack layer",
                    "E" => "Zone E — Near gate (load last)",
                    _ => zone
                };

            string instruction = isSingleEnd
                ? BuildInstructionSingleEnd(item, zone, isHeavy, isFragile, session.ContainerLIn)
                : BuildInstruction(item, zone, isHeavy, isFragile);

            steps.Add(new PackingStep(
                i + 1,
                $"Load: {item.DisplayName}",
                instruction,
                zoneLabel,
                [.. tags],
                null
            ));
        }

        // Volume overflow check
        if (totalVolUsed > containerVol * 0.85m)
            warnings.Add("Items may exceed 85% of container volume — consider removing some items or using a larger container.");

        // Phase 5: Efficiency scoring
        int totalChecks = zonesAssigned.Count;
        int checksPassed = totalChecks - safetyIssues;
        double volumeRatio = containerVol > 0 ? (double)(totalVolUsed / containerVol) : 0;
        double gapFillRatio = Math.Min(volumeRatio / 0.85, 1.0);
        int volPct = (int)Math.Min(volumeRatio * 100, 100);

        int efficiencyScore =
            (int)(Math.Min(volumeRatio, 0.85) / 0.85 * 40)
            + (totalChecks > 0 ? (int)((double)checksPassed / totalChecks * 30) : 30)
            + (safetyIssues == 0 ? 20 : 10)
            + (int)(gapFillRatio * 10);

        bool balanceWarning;
        if (isSingleEnd)
        {
            // Door-end stability: no more than 40% of total weight in front third (door-side)
            decimal totalWeight = items.Sum(i => i.WeightLbs ?? 0);
            decimal doorZoneWeight = zonesAssigned
                .Where(x => x.zone == "D" || x.zone == "E")
                .Sum(x => x.item.WeightLbs ?? 0);
            balanceWarning = totalWeight > 0 && doorZoneWeight > totalWeight * 0.4m;
            if (balanceWarning) warnings.Add("More than 40% of weight is near the door — move heavier items toward the back wall for stability during transport.");
        }
        else
        {
            // Balance warning: rough check — heavy items in zone A is good; if most heavy items end up in E, warn
            int heavyCount = zonesAssigned.Count(x => x.isHeavy);
            balanceWarning = heavyCount > 0 && zonesAssigned.Count(x => x.isHeavy && x.zone == "E") > heavyCount / 2;
            if (balanceWarning) warnings.Add("Most heavy items are near the gate — consider reordering for better weight distribution.");
        }

        return new PlacementResult(
            steps,
            Math.Clamp(efficiencyScore, 0, 100),
            Math.Round(totalVolUsed, 2),
            volPct,
            totalChecks > 0 ? (int)((double)checksPassed / totalChecks * 100) : 100,
            balanceWarning,
            warnings
        );
    }

    private static string AssignZoneRearOpen(SessionItem item, bool isHeavy, bool isOrientationLocked, int idx, int totalCount)
    {
        bool isHeavyAppliance = item.CatalogItem?.Category == "appliance" && isHeavy;
        bool isTall = isOrientationLocked && item.FinalHIn > 40;
        bool isBox = item.CatalogItem?.Category == "box" || item.DisplayName.Contains("Box", StringComparison.OrdinalIgnoreCase);
        bool isLast = idx >= totalCount - (int)Math.Ceiling(totalCount * 0.15);

        if (isHeavyAppliance) return "A";
        if (isTall) return "B";
        if (isLast) return "E";
        if (isBox) return "D";
        return "C";
    }

    private static string AssignZoneSingleEnd(SessionItem item, bool isHeavy, bool isOrientationLocked, int idx, int totalCount)
    {
        bool isHeavyAppliance = item.CatalogItem?.Category == "appliance" && isHeavy;
        bool isTall = isOrientationLocked && item.FinalHIn > 40;
        bool isBox = item.CatalogItem?.Category == "box" || item.DisplayName.Contains("Box", StringComparison.OrdinalIgnoreCase);
        bool isLast = idx >= totalCount - (int)Math.Ceiling(totalCount * 0.15);

        // Zone A: heavy items go to the back wall (deepest point)
        if (isHeavyAppliance) return "A";
        // Zone B: tall vertical items against side walls with e-track
        if (isTall) return "B";
        // Zone E: last items near the door (first out at destination)
        if (isLast) return "E";
        // Zone D: boxes stacked working toward door
        if (isBox) return "D";
        // Zone C: mid-weight furniture on center floor, back to front
        return "C";
    }

    private static string BuildInstruction(SessionItem item, string zone, bool isHeavy, bool isFragile)
    {
        var sb = new System.Text.StringBuilder();
        string orientation = item.Flags.Contains("upright") ? "upright (keep vertical)" : "flat or on its side";
        string dims = $"{item.FinalLIn}\" × {item.FinalWIn}\" × {item.FinalHIn}\"";

        sb.Append(zone switch
        {
            "A" => $"Place {item.DisplayName} ({dims}) against the cab wall. ",
            "B" => $"Stand {item.DisplayName} ({dims}) upright against the side wall. ",
            "C" => $"Position {item.DisplayName} ({dims}) on the floor in the center area. ",
            "D" => $"Stack {item.DisplayName} ({dims}) on top of floor items. ",
            "E" => $"Load {item.DisplayName} ({dims}) near the rear gate — this goes in last. ",
            _ => $"Load {item.DisplayName}. "
        });

        sb.Append($"Place {orientation}. ");

        if (isHeavy) sb.Append("This is heavy — use a dolly and get a helper. ");
        if (isFragile) sb.Append("FRAGILE — do not place anything heavy on top. ");
        if (item.Flags.Contains("upright")) sb.Append("Must stay upright at all times. ");

        return sb.ToString().Trim();
    }

    private static string BuildInstructionSingleEnd(SessionItem item, string zone, bool isHeavy, bool isFragile, decimal containerLIn)
    {
        var sb = new System.Text.StringBuilder();
        string orientation = item.Flags.Contains("upright") ? "upright (keep vertical)" : "flat or on its side";
        string dims = $"{item.FinalLIn}\" × {item.FinalWIn}\" × {item.FinalHIn}\"";

        if (zone == "B")
        {
            int nearestEtrack = (int)(Math.Round(item.FinalLIn / 48m) * 4);
            sb.Append($"Stand {item.DisplayName} ({dims}) upright against the side wall. Strap to the e-track at approximately {nearestEtrack} feet from the back wall. ");
        }
        else
        {
            sb.Append(zone switch
            {
                "A" => $"Walk {item.DisplayName} ({dims}) all the way to the back wall of the container. ",
                "C" => $"Position {item.DisplayName} ({dims}) on the center floor, working from the back wall toward the door. ",
                "D" => $"Stack {item.DisplayName} ({dims}) on top of floor items. Heaviest boxes go on the bottom, lightest on top. ",
                "E" => $"Load {item.DisplayName} ({dims}) near the roll-up door — this goes in last and comes off first at your destination. ",
                _ => $"Load {item.DisplayName}. "
            });
        }

        if (zone != "B") sb.Append($"Place {orientation}. ");

        if (isHeavy) sb.Append("This is heavy — use a dolly and get a helper. ");
        if (isFragile) sb.Append("FRAGILE — do not place anything heavy on top. ");
        if (item.Flags.Contains("upright")) sb.Append("Must stay upright at all times. ");
        if (zone == "B" && item.Flags.Contains("upright"))
            sb.Append("Container walls are steel-framed aluminum panels — safe to lean against. ");

        return sb.ToString().Trim();
    }
}
