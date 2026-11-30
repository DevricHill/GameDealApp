using GameDealApp.Main_Features.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http.Json;
using System.Text;

namespace GameDealApp.Main_Features.Services
{
    public class AppDetailsService
    {
        HttpClient client;

        public AppDetailsService(HttpClient _client)
        {
            client = _client;
        }

        public async Task<AppDetails?> GetAppDetailsAsync(string appId)
        {
            if (string.IsNullOrEmpty(appId)) return null;

            var url = $"https://store.steampowered.com/api/appdetails?appids={appId}&cc=us&l=english";

            var response = await client.GetAsync(url);

            if (!response.IsSuccessStatusCode) return null;

            var gameDetails = await response.Content.ReadFromJsonAsync<Dictionary<string, SteamAppResponse>>();

            if (gameDetails == null || !gameDetails.TryGetValue(appId, out var app) || !app.Success) return null;

            return app.Data;
        }
    }
}
