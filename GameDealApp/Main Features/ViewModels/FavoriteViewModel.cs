using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GameDealApp.DB;
using GameDealApp.Main_Features.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Text;

namespace GameDealApp.Main_Features.ViewModels
{
    public partial class FavoriteViewModel : BaseViewModel
    {
        IConnectivity connectivity;
        readonly FavoriteManager manager;

        public FavoriteViewModel(IConnectivity _connectivity, FavoriteManager _manager) 
        { 
            connectivity = _connectivity;
            manager = _manager;
        }

        [ObservableProperty]
        FavoriteGame? favoriteSelected;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(FavoriteText))]
        bool isFavorite;

        public string FavoriteText { get { return IsFavorite ? "Saved to Favorites" : "Save as Favorite"; } }

        public void CheckIfFavorite(int id)
        {
            IsFavorite = manager.Contains(id);
        }

        

        public ObservableCollection<FavoriteGame> FavoriteGameList { get; } = new ObservableCollection<FavoriteGame>();

        [RelayCommand]
        async Task CheckOnFavorite()
        {
            if (Favorite == null || Favorite.Id == 0) return;

            if (manager.Add(Favorite))
            {
                IsFavorite = true;
            }
            else
            {
                manager.Remove(Favorite.Id);
                IsFavorite = false;
            }
        }

        [RelayCommand]
        async Task GetFavorite()
        {
            var result = manager.GetList();
            Debug.WriteLine($"Favorites found: {result?.Count ?? 0}");

            if (result == null) return;

            FavoriteGameList.Clear();

            foreach(var game in result)
            {
                FavoriteGameList.Add(game);
            }

        }

        [RelayCommand]
        async Task RemoveFavorite(FavoriteGame favoriteGame)
        {
            if (favoriteGame == null) return;

            manager.Remove(favoriteGame.Id);

            await Shell.Current.DisplayAlertAsync("Removed", $"{favoriteGame.Name} has been removed from Favorites.", "Ok");
            FavoriteGameList.Remove(favoriteGame);
        }

        [RelayCommand]
        async Task GoToDetailsAsync(FavoriteGame game)
        {

            if (game.Id == 0) return;

            await Shell.Current.GoToAsync(nameof(DetailsPage), true, new Dictionary<string, object>
            {
                { "AppId", game.Id }
            });
        }
    }
}
