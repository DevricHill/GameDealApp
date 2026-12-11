using GameDealApp.Features.DTO;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Json;
using System.Text;

namespace GameDealApp.Features.Service
{
    public interface IGameDealApiService
    {
        Task<List<GameCardsDto>> GetFeaturedGamesAsync();
        Task<List<GameCardsDto>> SearchGamesAsync(string query);
        Task<GameDetailsDto?> GetGameDetailsAsync(int appId);
    }

    public class GameDealApiService : IGameDealApiService
    {
        HttpClient client;

        public GameDealApiService(HttpClient _client)
        {
            client = _client;
        }

        public async Task<List<GameCardsDto>> GetFeaturedGamesAsync()
        {
            return await client.GetFromJsonAsync<List<GameCardsDto>>("featured") ?? new List<GameCardsDto>();
        }

        public async Task<GameDetailsDto?> GetGameDetailsAsync(int appId)
        {
            var response = await client.GetAsync($"{appId}/details");

            if (response.StatusCode == HttpStatusCode.NotFound || !response.IsSuccessStatusCode) return null;

            return await response.Content.ReadFromJsonAsync<GameDetailsDto>();
        }

        public async Task<List<GameCardsDto>> SearchGamesAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return new List<GameCardsDto>();

            var queried = Uri.EscapeDataString(query.Trim());
            var endpoint = $"search?query={queried}";

            var results = await client.GetFromJsonAsync<List<GameCardsDto>>(endpoint);

            return results ?? new List<GameCardsDto>();
        }
    }

}
