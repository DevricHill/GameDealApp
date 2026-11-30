using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GameDealApp.Main_Features.Models;
using GameDealApp.Main_Features.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace GameDealApp.Main_Features.ViewModels
{
    public partial class SteamViewModel : BaseViewModel
    {
        SteamServices steamServices;
        IConnectivity connectivity;

        public SteamViewModel(SteamServices _steamServices, IConnectivity _connectivity)
        {
            steamServices = _steamServices;
            connectivity = _connectivity;
        }

        public ObservableCollection<FeaturedItem> FeaturedItemList { get; } = new ObservableCollection<FeaturedItem>();

        [ObservableProperty]
        FeaturedItem? selectedItem;


        partial void OnSelectedItemChanged(FeaturedItem? value)
        {
            if(value == null)
            {
                selectedItem = null;
                return;
            }
            selectedItem = value;
        }

        [RelayCommand]
        async Task GetSteamFeaturedResponsesAsync()
        {
            if (IsBusy) return;
            if (connectivity.NetworkAccess != NetworkAccess.Internet)
            { 
                await Shell.Current.DisplayAlertAsync("Error", "No internet, try again later!", "Ok");
                return;
            }

            try
            {
                IsBusy = true;
                var list = await steamServices.GetSteamFeaturedResponseAsync();
                await Task.Delay(2000);
                FeaturedItemList.Clear();

                foreach (var response in list)
                {
                    FeaturedItemList.Add(response);
                }

                
                
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", $"Could not get games: {ex.Message}", "Ok");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]

        async Task GoToDetailsAsync(FeaturedItem featuredItem)
        {
            if(featuredItem == null) return;

            await Shell.Current.GoToAsync(nameof(DetailsPage), true, new Dictionary<string, object>
            {
                { "FeaturedItem", featuredItem }
            });
        }


    }
}
