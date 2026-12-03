using System;
using System.Collections.Generic;
using System.Text;

namespace GameDealApp.Main_Features.Services
{
    public class CheapSharkService
    {
        HttpClient httpClient;

        public CheapSharkService(HttpClient _httpClient)
        {
            httpClient = _httpClient;
        }

        public async Task GetPriceItems(string appId)
        {
            var url = $"https://www.cheapshark.com/api/1.0/games?steamAppID={appId}";
        }

    }
}
