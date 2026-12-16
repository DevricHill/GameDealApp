using GameDealApp.Features.DTO;
using Microsoft.Extensions.Logging;
using System.Net.Http.Json;

namespace GameDealApp.Features.Service
{
    public interface IGameApiService
    {
        Task<List<GameCardsDto>?> GetFeaturedGamesAsync(CancellationToken ct = default);
        Task<List<GameCardsDto>?> SearchGamesAsync(string query, CancellationToken ct = default);
        Task<GameDetailsDto?> GetGameDetailsAsync(int appId, CancellationToken ct = default);
    }

    public interface IDealsApiService
    {
        Task<DealDto?> GetDealInfoAsync(GameDetailsDto game, CancellationToken ct = default);
    }

    public class GameService : IGameApiService, IDealsApiService
    {
        HttpClient client;
        ILogger<GameService> logger;

        public GameService(HttpClient _client, ILogger<GameService> _logger)
        {
            client = _client;
            logger = _logger;
        }

        public string StoreLogoUrl(int storeId) => $"{client.BaseAddress}deals/stores/{storeId}/logo";

        public async Task<List<GameDealsStoresDto>?> GetStoresAsync(CancellationToken ct = default)
        {
            logger.LogDebug("Calling endpoint: {Url}", client.BaseAddress?.ToString() + "deals/stores");

            var stores = await client.GetFromJsonAsync<List<GameDealsStoresDto>>($"deals/stores", ct);

            
            logger.LogInformation("Fetched {Count} deal stores", stores?.Count ?? 0);

            return stores;
        }

        public async Task<DealDto?> GetDealInfoAsync(GameDetailsDto game, CancellationToken ct = default)
        {
            if (game is null) return null;

            logger.LogDebug("Calling endpoint: {Url}", client.BaseAddress?.ToString() + "deals/search?title={Uri.EscapeDataString(game.Name)}");

            List<GameDealsDto>? result = await client.GetFromJsonAsync<List<GameDealsDto>>($"deals/search?title={Uri.EscapeDataString(game.Name)}", ct);

            logger.LogInformation("Fetched {Count} game deals", result?.Count ?? 0);

            var item = result?.FirstOrDefault(i => i.SteamId == game.AppId);

            if(item is null) return new DealDto(result, null, null);

            logger.LogDebug("Calling endpoint: {Url}", client.BaseAddress?.ToString() + $"deals/details?id={item.GameId}");

            var details = await client.GetFromJsonAsync<GameDealsDetailsDto>($"deals/details?id={item.GameId}", ct);

            logger.LogInformation("Fetched {Count} deals", details?.Deals.Count ?? 0);

            return new DealDto(result, details, null);
        }

        public async Task<List<GameCardsDto>?> GetFeaturedGamesAsync(CancellationToken ct = default)
        {
            logger.LogDebug("Calling endpoint: {Url}", client.BaseAddress?.ToString() + "games/featured");

            var featured = await client.GetFromJsonAsync<List<GameCardsDto>>("games/featured") ?? null;

            logger.LogInformation("Fetched {Count} featured games", featured?.Count ?? 0);

            return featured;
        }

        public async Task<GameDetailsDto?> GetGameDetailsAsync(int appId, CancellationToken ct = default)
        {

            logger.LogDebug("Calling endpoint: {Url}", client.BaseAddress?.ToString() + $"games/{appId}/details");

            var response = await client.GetAsync($"games/{appId}/details", ct);

            
            if (!response.IsSuccessStatusCode) return null;

            var gameDetail = await response.Content.ReadFromJsonAsync<GameDetailsDto>(ct);

            logger.LogInformation("Fetched {Name}", gameDetail?.Name ?? "None");

            return gameDetail;
        }

        public async Task<List<GameCardsDto>?> SearchGamesAsync(string query, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(query)) return null;

            var queried = Uri.EscapeDataString(query.Trim());
            var endpoint = $"games/search?query={queried}";

            logger.LogDebug("Calling endpoint: {Url}", client.BaseAddress?.ToString() + endpoint);

            var results = await client.GetFromJsonAsync<List<GameCardsDto>>(endpoint, ct);

            logger.LogInformation("Fetched {Count} searched games", results?.Count ?? 0);

            return results;
        }
    }

}
