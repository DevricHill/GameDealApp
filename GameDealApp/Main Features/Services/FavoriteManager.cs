using GameDealApp.Main_Features.Models;
using GameDealApp.Main_Features.Services;
using System;
using System.Collections.Generic;
using System.Text;


namespace GameDealApp.DB
{
    public class FavoriteManager : ICRUD<FavoriteGame>
    {
        GameContext gameContext;

        public FavoriteManager(GameContext _gameContext)
        {
            gameContext = _gameContext;
        }

        void Save()
        {
            gameContext.SaveChangesAsync();
        }

        public bool Contains(int id)
        {
            var favorite = gameContext.FavoriteGames.Find(id);

            return favorite != null;
        }

        public bool Add(FavoriteGame favorite)
        {
            foreach(var index in gameContext.FavoriteGames)
            {
                if (index.Id == favorite.Id) return false;
            }

            gameContext.FavoriteGames.Add(favorite);
            Save();
            return true;
        }

        public List<FavoriteGame> GetList()
        {
            return gameContext.FavoriteGames.ToList();
        }

        public bool Remove(int id)
        {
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
