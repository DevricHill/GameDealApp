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

        public ObservableCollection<FavoriteGame> FavoriteGameList { get; } = new ObservableCollection<FavoriteGame>();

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

        
    }
}
