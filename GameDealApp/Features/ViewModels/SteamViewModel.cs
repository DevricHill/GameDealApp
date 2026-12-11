
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GameDealApp.Features.DTO;
using GameDealApp.Features.Service;
using System.Collections.ObjectModel;
using System.Diagnostics;
namespace GameDealApp.Features.ViewModels
{
    public partial class SteamViewModel : BaseViewModel
    {
        IGameDealApiService service;
        IConnectivity connectivity;

        public SteamViewModel(IGameDealApiService _service, IConnectivity _connectivity)
        {
            service = _service;
            connectivity = _connectivity;
        }

        public ObservableCollection<GameCardsDto> FeaturedItemList { get; } = new ObservableCollection<GameCardsDto>();

        [ObservableProperty]
        GameCardsDto? selectedItem;


        partial void OnSelectedItemChanged(GameCardsDto? value)
        {
            AppId = value?.AppId ?? 0;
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
                var list = await service.GetFeaturedGamesAsync();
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
