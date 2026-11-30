
using GameDealApp.Main_Features.Models;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Text;

namespace GameDealApp.Main_Features.Services
{
    public class SteamServices
    {
        HttpClient client;
        public List<FeaturedItem>? NewRelease { get; private set; }
        public List<FeaturedItem>? TopSeller { get; private set; }
        public List<FeaturedItem>? Specials { get; private set; }

        public SteamServices(HttpClient _client) 
        { 
            client = _client;
        }

        public async Task<List<FeaturedItem>?> GetSteamFeaturedResponseAsync()
        {
            var url = "https://store.steampowered.com/api/featuredcategories?cc=us";

            var response = await client.GetAsync(url);

            if (!response.IsSuccessStatusCode) return new List<FeaturedItem>();

            var featured = await response.Content.ReadFromJsonAsync<SteamFeaturedResponse>(); 

            NewRelease = featured?.NewReleases?.Items ?? new List<FeaturedItem>();
            TopSeller = featured?.TopSellers?.Items ?? new List<FeaturedItem>();
            Specials = featured?.Specials?.Items ?? new List<FeaturedItem>();
            

            List<FeaturedItem> TotalList = (from game in NewRelease.Concat(TopSeller).Concat(Specials) 
                                            where game != null && game.HeaderImage != null && game.Type == 0
                                            select game)
                                            .OrderBy(game => game.FinalPrice).DistinctBy(game => game.Id).ToList();

            return TotalList;
        }


    }
}
