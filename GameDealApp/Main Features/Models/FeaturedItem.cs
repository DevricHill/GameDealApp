using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace GameDealApp.Main_Features.Models
{
    public class FeaturedItem
    {
        [JsonPropertyName("id")] public int Id { get; set; } // Steam App ID
        [JsonPropertyName("name")] public string Name { get; set; } = "";

        [JsonPropertyName("final_price")] public decimal? FinalPriceCents { get; set; }
        [JsonIgnore] public decimal? FinalPrice { get { return FinalPriceCents > 0 ? FinalPriceCents / 100m : null; }  }

        [JsonPropertyName("original_price")] public decimal? OriginalPriceCents { get; set; }
        [JsonIgnore] public decimal? OriginalPrice { get { return OriginalPriceCents > 0 ? OriginalPriceCents / 100m : null; } }

        [JsonPropertyName("discount_percent")] public decimal? DiscountPercent { get { return field > 0 ? field : null; } set; }
        [JsonPropertyName("header_image")] public string HeaderImage { get; set; } = "";
        [JsonPropertyName("type")] public int Type { get; set; }

    }
}
