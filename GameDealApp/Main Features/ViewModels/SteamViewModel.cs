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

            GetSteamFeaturedResponsesAsync();
        }

        public ObservableCollection<FeaturedItem> FeaturedItemList { get; } = new ObservableCollection<FeaturedItem>();

        [ObservableProperty]
        FeaturedItem? selectedItem;


        partial void OnSelectedItemChanged(FeaturedItem? value)
        {
            AppId = value?.Id ?? 0;
        }

        [RelayCommand]
        async Task GetSteamFeaturedResponsesAsync()
        {
            if (IsBusy) return;

            if (connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                await Shell.Current.DisplayAlertAsync("No Internet", "Please connect to the interent!", "Ok");
                return;
            }

            try
            {
                IsBusy = true;
                var list = await steamServices.GetSteamFeaturedResponseAsync();
                FeaturedItemList.Clear();

                foreach (var response in list)
                {
                    FeaturedItemList.Add(response);
                }

                
                
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", $"Could retrieve info: {ex.Message}", "Ok");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]

        async Task GoToDetailsAsync()
        {

            if(AppId == 0) return;

            await Shell.Current.GoToAsync(nameof(DetailsPage), true, new Dictionary<string, object>
            {
                { "AppId", AppId }
            });
        }


    }
}
