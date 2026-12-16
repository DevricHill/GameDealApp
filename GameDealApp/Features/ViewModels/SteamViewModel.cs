
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GameDealApp.Features.DTO;
using GameDealApp.Features.Service;
using System.Collections.ObjectModel;
namespace GameDealApp.Features.ViewModels
{
    public partial class SteamViewModel : BaseViewModel
    {
        GameService service;
        IConnectivity connectivity;

        CancellationTokenSource? cts;

        private void Canceled()
        {
            cts?.Cancel();
            cts?.Dispose();
            cts = new CancellationTokenSource();
        }

        public SteamViewModel(GameService _service, IConnectivity _connectivity)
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

            Canceled();

            try
            {
                IsBusy = true;
                var list = await service.GetFeaturedGamesAsync(cts.Token);

                if (cts.Token.IsCancellationRequested) return;

                FeaturedItemList.Clear();

                foreach (var response in list)
                {
                    FeaturedItemList.Add(response);
                }

                
                
            }
            catch (OperationCanceledException)
            {

            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Error", $"Could not retrieve info: {ex.Message}", "Ok");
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
