using GameDealApp.Features.DB;
using Microsoft.Extensions.Logging;

namespace GameDealApp.Features.Service
{
    public class FavoriteManager : ICRUD<FavoriteGame>
    {
        GameContext gameContext;
        ILogger<FavoriteManager> logger;

        public FavoriteManager(GameContext _gameContext, ILogger<FavoriteManager> _logger)
        {
            gameContext = _gameContext;
            logger = _logger;
        }

        void Save()
        {
            gameContext.SaveChangesAsync();
            logger.LogDebug("Saving...");
        }

        public bool Contains(int id)
        {
            logger.LogDebug($"Finding {id}...");

            var favorite = gameContext.FavoriteGames.Find(id);
            return favorite != null;
        }

        public bool Add(FavoriteGame favorite)
        {
            foreach(var index in gameContext.FavoriteGames)
            {
                if (index.Id == favorite.Id) return false;
            }

            logger.LogDebug($"Adding {favorite.Name}...");

            gameContext.FavoriteGames.Add(favorite);
            Save();
            return true;
        }

        public List<FavoriteGame> GetList()
        {
            logger.LogDebug("Getting favorites...");

            return gameContext.FavoriteGames.ToList();
        }

        public bool Remove(int id)
        {
            logger.LogDebug($"Removing {id}...");

            var favorite = gameContext.FavoriteGames.Find(id);

            if (favorite != null)
            {
                gameContext.FavoriteGames.Remove(favorite);
                Save();
                return true;
            }
            return false;
        }

        public bool Update(FavoriteGame favorite)
        {
            return false;
        }
    }
}
