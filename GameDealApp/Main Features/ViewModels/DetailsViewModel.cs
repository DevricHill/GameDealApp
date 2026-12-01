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
    [QueryProperty(nameof(AppId), "AppId")]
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
