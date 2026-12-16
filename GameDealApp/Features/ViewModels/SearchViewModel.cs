using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GameDealApp.Features.DTO;
using GameDealApp.Features.Service;
using System.Collections.ObjectModel;


namespace GameDealApp.Features.ViewModels
{
    public partial class SearchViewModel : BaseViewModel
    {
        GameService service;
        IConnectivity connectivity;
        CancellationTokenSource? cts;

        public SearchViewModel(GameService _service, IConnectivity _connectivity)
        {
            service = _service;
            connectivity = _connectivity;
        }

        private void Canceled()
        {
            cts?.Cancel();
            cts?.Dispose();
            cts = new CancellationTokenSource();
        }

        public ObservableCollection<GameCardsDto> ListSearched { get; } = new ObservableCollection<GameCardsDto>();


        [ObservableProperty]
        GameCardsDto? selectedGame;

        partial void OnSelectedGameChanged(GameCardsDto? value)
        {
            AppId = value?.AppId ?? 0;
        }


        [RelayCommand]
        public async Task GetSearchResult()
        {
            if (IsBusy) return;

            if (string.IsNullOrEmpty(GameName))
            {
                await Shell.Current.DisplayAlertAsync("Unfilled Searchbar", "Please fill in the search bar with the game you want to find.", "Ok");
                return;
            }

            if (connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                await Shell.Current.DisplayAlertAsync("No Internet", "Please connect to the interent!", "Ok");
                return;
            }

            Canceled();

            try
            {
                IsBusy = true;
                ListSearched.Clear();

                var list = await service.SearchGamesAsync(GameName, cts.Token);

                if (list == null || list.Count == 0)
                {
                    await Shell.Current.DisplayAlertAsync("Does not exist!", $"The item {GameName} does not exist on steam. Please search for something else.", "Ok");
                    return;
                }

                foreach (var item in list) ListSearched.Add(item);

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
        async Task GoToDetailsAsync(GameCardsDto? game)
        {
            if (game == null || game.AppId == 0) return;

            
            await Shell.Current.GoToAsync(nameof(DetailsPage), true, new Dictionary<string, object>
            {
                { "AppId", game.AppId }
            });
        }

    }
}
