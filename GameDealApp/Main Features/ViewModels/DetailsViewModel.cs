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
    [QueryProperty(nameof(Item), "FeaturedItem")]
    public partial class DetailsViewModel : BaseViewModel
    {
        IConnectivity connectivity;
        AppDetailsService appDetailsService;



        public DetailsViewModel(AppDetailsService _appDetailsService, IConnectivity _connectivity)
        {
            appDetailsService = _appDetailsService;
            connectivity = _connectivity;
        }

        [ObservableProperty]
        FeaturedItem? item;

        [ObservableProperty]
        AppDetails? currentDetails;

        partial void OnItemChanged(FeaturedItem value)
        {
            if (value == null) return;
            GetAppDetailsCommand.Execute(null);
        }

        [RelayCommand]
        async Task GetAppDetailsAsync()
        {
           

            if (connectivity.NetworkAccess != NetworkAccess.Internet) return;

            if (Item == null) return;

            try
            {
                IsBusy = true;
                CurrentDetails = await appDetailsService.GetAppDetailsAsync(Item.Id.ToString());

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
    }
}
