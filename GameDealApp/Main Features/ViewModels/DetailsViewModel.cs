using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GameDealApp.DB;
using GameDealApp.Main_Features.Models;
using GameDealApp.Main_Features.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Text;

namespace GameDealApp.Main_Features.ViewModels
{
    [QueryProperty(nameof(AppId), "AppId")]
    public partial class DetailsViewModel : BaseViewModel
    {
        IConnectivity connectivity;
        AppDetailsService appDetailsService;
        
        FavoriteManager favoriteManager;

        public DetailsViewModel(AppDetailsService _appDetailsService, IConnectivity _connectivity, FavoriteManager _favoriteManager)
        {
            appDetailsService = _appDetailsService;
            connectivity = _connectivity;
            favoriteManager = _favoriteManager;
        }

        [ObservableProperty]
        AppDetails? currentDetails;

        protected override void AppIdChange(int value)
        {
            if (value == 0) return;
            GetAppDetailsCommand.Execute(null);
        }

        [RelayCommand]
        async Task GetAppDetailsAsync()
        {


            if (connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                await Shell.Current.DisplayAlertAsync("No Internet", "Please connect to the interent!", "Ok");
                return;
            }

            if (AppId == 0) return;

            try
            {
                IsBusy = true;
                CurrentDetails = await appDetailsService.GetAppDetailsAsync(AppId.ToString());

                if (CurrentDetails == null) return;

                Favorite = new FavoriteGame
                {
                    Id = AppId,
                    Name = CurrentDetails.Name,
                    Description = CurrentDetails.ShortDescription,
                    Image = CurrentDetails.HeaderImage,
                    Price = CurrentDetails.FinalPrice,
                    TimeAdded = DateTime.Now
                };

                await Task.Delay(2000);
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "Ok");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        async Task CheckOnFavorite()
        {
            Debug.WriteLine("Trying to add favorite");
            if (Favorite == null) return;

            bool isFavorite = favoriteManager.Add(Favorite);

            if (isFavorite)
            {
                Debug.WriteLine("Added " + Favorite.Name);
                await Shell.Current.DisplayAlertAsync("Added", $"{Favorite.Name} has been added!", "Ok");
            }
            else
            {
                Debug.WriteLine("Removed " + Favorite.Name);
                favoriteManager.Remove(Favorite.Id);
                await Shell.Current.DisplayAlertAsync("Removed", $"{Favorite.Name} has been removed!", "Ok");
            }
        }

    }
}
