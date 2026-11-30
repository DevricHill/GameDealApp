using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace GameDealApp.Main_Features.Models
{
    public class SteamAppResponse
    {
        [JsonPropertyName("success")] public bool Success { get; set; }
        [JsonPropertyName("data")] public AppDetails? Data { get; set; }
    }
}
