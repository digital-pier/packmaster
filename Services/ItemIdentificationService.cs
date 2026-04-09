using Anthropic.SDK;
using Anthropic.SDK.Messaging;
using PackMaster.Data;
using PackMaster.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace PackMaster.Services;

public class ItemIdentificationService(AnthropicClient claude, AppDbContext db)
{
    // Stub: for prototype, return preset items + demonstrate where real vision call goes
    public async Task<List<IdentifiedItem>> IdentifyFromImageAsync(string base64Image)
    {
        // === REAL IMPLEMENTATION POINT ===
        // Replace the preset below with an actual Claude vision call:
        //
        // var messages = new List<Message>
        // {
        //     new Message
        //     {
        //         Role = RoleType.User,
        //         Content = new List<ContentBase>
        //         {
        //             new ImageContent
        //             {
        //                 Source = new ImageSource { MediaType = "image/jpeg", Data = base64Image }
        //             },
        //             new TextContent
        //             {
        //                 Text = "Examine this image and identify every distinct item you can see that would need to be packed or moved. For each item provide: canonical_name, brand (if visible), model (if visible), category (appliance|furniture|electronics|box|soft_good|other), size_estimate (small|medium|large|xl), confidence (0-100). Respond ONLY with a JSON array."
        //             }
        //         }
        //     }
        // };
        // var parameters = new MessageParameters
        // {
        //     Model = AnthropicModels.Claude46Sonnet,
        //     MaxTokens = 1000,
        //     Messages = messages
        // };
        // var response = await claude.Messages.GetClaudeMessageAsync(parameters);
        // var identified = JsonSerializer.Deserialize<List<AiIdentifiedItem>>(response.Message.ToString() ?? "[]");

        // Prototype stub — returns 3 common items
        var presetItems = new[]
        {
            new { canonical_name = "Queen Mattress", brand = (string?)null, category = "furniture", confidence = 90 },
            new { canonical_name = "Standard Sofa (3-seat)", brand = (string?)null, category = "furniture", confidence = 85 },
            new { canonical_name = "Medium Moving Box (3.0 cu ft)", brand = "U-Haul", category = "box", confidence = 78 },
        };

        var results = new List<IdentifiedItem>();
        foreach (var p in presetItems)
        {
            var catalog = await db.ItemCatalog
                .Where(i => EF.Functions.ILike(i.CanonicalName, $"%{p.canonical_name}%"))
                .FirstOrDefaultAsync();

            results.Add(new IdentifiedItem
            {
                CatalogItem = catalog,
                AiName = p.canonical_name,
                AiBrand = p.brand,
                Confidence = p.confidence,
                DimensionSource = catalog != null ? (catalog.DimensionTier <= 2 ? "manufacturer" : "ai") : "ai"
            });
        }
        return results;
    }
}

public class IdentifiedItem
{
    public ItemCatalog? CatalogItem { get; set; }
    public string AiName { get; set; } = "";
    public string? AiBrand { get; set; }
    public int Confidence { get; set; }
    public string DimensionSource { get; set; } = "ai";
}
