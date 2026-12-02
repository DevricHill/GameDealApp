using GameDealApp.Main_Features.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameDealApp.Main_Features.Services
{
    public class GameContext : DbContext
    {
        
        public DbSet<FavoriteGame> FavoriteGames { get; set; }

        public GameContext(DbContextOptions<GameContext> options) : base(options) 
        { 
           
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var path = Path.Combine(FileSystem.AppDataDirectory, "game.db");
            optionsBuilder.UseSqlite($"Data Source={path}");
        }

    }

}
