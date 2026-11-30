using GameDealApp.Main_Features.Models;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace GameDealApp.Main_Features.Services
{
    public class SearchService
    {
        HttpClient httpClient;

        public SearchService(HttpClient _httpClient)
        {
            httpClient = _httpClient;
        }

        public async Task<List<SearchedGame>> GetSteamSearchedGamesAsync(string name)
        {
            if (string.IsNullOrEmpty(name)) return new();

            var url = $"https://store.steampowered.com/api/storesearch/?term={Uri.EscapeDataString(name)}&cc=us&l=english";
            var response = await httpClient.GetAsync(url);

            if(!response.IsSuccessStatusCode) return new();

            var result = await response.Content.ReadFromJsonAsync<SearchItem>();

            return result?.GameList ?? new();
        }
    }
}
