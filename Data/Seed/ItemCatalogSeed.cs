using System.Text.Json;
using PackMaster.Models;

namespace PackMaster.Data.Seed;

public static class ItemCatalogSeed
{
    public static List<ItemCatalog> GetItems() =>
    [
        // Appliances - manufacturer specs (tier 1)
        new() { CanonicalName = "Washing Machine", Brand = "Samsung", ModelNumber = "WF45R6100AW", Category = "appliance", DimensionTier = 1, VerifiedL = 27, VerifiedW = 27, VerifiedH = 38.75m, VerifiedWeightLbs = 185, IsOrientationLocked = true, TypicalFlags = "[\"heavy\"]", ConfidenceScore = 95 },
        new() { CanonicalName = "Dryer", Brand = "LG", ModelNumber = "DLEX3900W", Category = "appliance", DimensionTier = 1, VerifiedL = 27, VerifiedW = 27, VerifiedH = 38.75m, VerifiedWeightLbs = 124, IsOrientationLocked = true, TypicalFlags = "[\"heavy\"]", ConfidenceScore = 95 },
        new() { CanonicalName = "Refrigerator", Brand = "GE", ModelNumber = "GTS18HGNRWW", Category = "appliance", DimensionTier = 1, VerifiedL = 28.25m, VerifiedW = 32.5m, VerifiedH = 66.5m, VerifiedWeightLbs = 215, IsOrientationLocked = true, TypicalFlags = "[\"heavy\",\"upright\"]", ConfidenceScore = 95 },
        new() { CanonicalName = "Stove", Brand = "Whirlpool", ModelNumber = "WFE515S0JS", Category = "appliance", DimensionTier = 1, VerifiedL = 29.88m, VerifiedW = 25.63m, VerifiedH = 47.13m, VerifiedWeightLbs = 143, IsOrientationLocked = true, TypicalFlags = "[\"heavy\"]", ConfidenceScore = 95 },

        // Mattresses (tier 2)
        new() { CanonicalName = "Twin Mattress", Category = "furniture", Subcategory = "mattress", DimensionTier = 2, VerifiedL = 75, VerifiedW = 38, VerifiedH = 10, VerifiedWeightLbs = 50, TypicalFlags = "[]", ConfidenceScore = 80 },
        new() { CanonicalName = "Full Mattress", Category = "furniture", Subcategory = "mattress", DimensionTier = 2, VerifiedL = 75, VerifiedW = 54, VerifiedH = 10, VerifiedWeightLbs = 65, TypicalFlags = "[]", ConfidenceScore = 80 },
        new() { CanonicalName = "Queen Mattress", Category = "furniture", Subcategory = "mattress", DimensionTier = 2, VerifiedL = 80, VerifiedW = 60, VerifiedH = 11, VerifiedWeightLbs = 80, TypicalFlags = "[]", ConfidenceScore = 80 },
        new() { CanonicalName = "King Mattress", Category = "furniture", Subcategory = "mattress", DimensionTier = 2, VerifiedL = 80, VerifiedW = 76, VerifiedH = 11, VerifiedWeightLbs = 110, TypicalFlags = "[]", ConfidenceScore = 80 },

        // TVs (tier 2)
        new() { CanonicalName = "55-inch TV", Category = "electronics", Subcategory = "television", DimensionTier = 2, VerifiedL = 3.1m, VerifiedW = 48.5m, VerifiedH = 28.3m, VerifiedWeightLbs = 33, IsOrientationLocked = true, TypicalFlags = "[\"fragile\",\"upright\"]", ConfidenceScore = 75 },
        new() { CanonicalName = "65-inch TV", Category = "electronics", Subcategory = "television", DimensionTier = 2, VerifiedL = 3.4m, VerifiedW = 57.1m, VerifiedH = 33.0m, VerifiedWeightLbs = 55, IsOrientationLocked = true, TypicalFlags = "[\"fragile\",\"upright\"]", ConfidenceScore = 75 },
        new() { CanonicalName = "75-inch TV", Category = "electronics", Subcategory = "television", DimensionTier = 2, VerifiedL = 3.5m, VerifiedW = 66.5m, VerifiedH = 38.3m, VerifiedWeightLbs = 75, IsOrientationLocked = true, TypicalFlags = "[\"fragile\",\"upright\"]", ConfidenceScore = 75 },

        // Moving boxes (tier 1 - U-Haul specs)
        new() { CanonicalName = "Small Moving Box (1.5 cu ft)", Brand = "U-Haul", Category = "box", DimensionTier = 1, VerifiedL = 16, VerifiedW = 12.5m, VerifiedH = 12.5m, VerifiedWeightLbs = 1, TypicalFlags = "[]", ConfidenceScore = 95 },
        new() { CanonicalName = "Medium Moving Box (3.0 cu ft)", Brand = "U-Haul", Category = "box", DimensionTier = 1, VerifiedL = 18, VerifiedW = 18, VerifiedH = 16, VerifiedWeightLbs = 1.5m, TypicalFlags = "[]", ConfidenceScore = 95 },
        new() { CanonicalName = "Large Moving Box (4.5 cu ft)", Brand = "U-Haul", Category = "box", DimensionTier = 1, VerifiedL = 18, VerifiedW = 18, VerifiedH = 24, VerifiedWeightLbs = 2, TypicalFlags = "[]", ConfidenceScore = 95 },
        new() { CanonicalName = "XL Moving Box (6.0 cu ft)", Brand = "U-Haul", Category = "box", DimensionTier = 1, VerifiedL = 24, VerifiedW = 18, VerifiedH = 24, VerifiedWeightLbs = 2.5m, TypicalFlags = "[]", ConfidenceScore = 95 },
        new() { CanonicalName = "Wardrobe Box", Brand = "U-Haul", Category = "box", DimensionTier = 1, VerifiedL = 24, VerifiedW = 20, VerifiedH = 46, VerifiedWeightLbs = 8, IsOrientationLocked = true, TypicalFlags = "[\"upright\"]", ConfidenceScore = 95 },
        new() { CanonicalName = "Dish Pack Box", Brand = "U-Haul", Category = "box", DimensionTier = 1, VerifiedL = 18, VerifiedW = 18, VerifiedH = 28, VerifiedWeightLbs = 3, TypicalFlags = "[\"fragile\"]", ConfidenceScore = 95 },

        // Furniture (tier 2)
        new() { CanonicalName = "Standard Sofa (3-seat)", Category = "furniture", Subcategory = "sofa", DimensionTier = 2, VerifiedL = 84, VerifiedW = 38, VerifiedH = 35, VerifiedWeightLbs = 250, TypicalFlags = "[\"heavy\"]", ConfidenceScore = 75 },
        new() { CanonicalName = "Sectional Sofa (L-shape)", Category = "furniture", Subcategory = "sofa", DimensionTier = 2, VerifiedL = 110, VerifiedW = 85, VerifiedH = 35, VerifiedWeightLbs = 350, TypicalFlags = "[\"heavy\"]", ConfidenceScore = 75 },
        new() { CanonicalName = "Queen Bed Frame (assembled)", Category = "furniture", Subcategory = "bed", DimensionTier = 2, VerifiedL = 85, VerifiedW = 62, VerifiedH = 48, VerifiedWeightLbs = 120, TypicalFlags = "[\"heavy\"]", ConfidenceScore = 75 },
        new() { CanonicalName = "Standard Dresser (6-drawer)", Category = "furniture", Subcategory = "dresser", DimensionTier = 2, VerifiedL = 20, VerifiedW = 60, VerifiedH = 52, VerifiedWeightLbs = 150, TypicalFlags = "[\"heavy\"]", ConfidenceScore = 75 },
        new() { CanonicalName = "Dining Table (4-person)", Category = "furniture", Subcategory = "table", DimensionTier = 2, VerifiedL = 60, VerifiedW = 36, VerifiedH = 30, VerifiedWeightLbs = 100, TypicalFlags = "[\"heavy\"]", ConfidenceScore = 75 },
    ];
}
