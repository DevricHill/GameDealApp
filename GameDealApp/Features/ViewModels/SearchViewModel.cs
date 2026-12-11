using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GameDealApp.Features.DTO;
using GameDealApp.Features.Service;
using GameDealApp.Main_Features.Models;
using System.Collections.ObjectModel;


namespace GameDealApp.Features.ViewModels
{
    public partial class SearchViewModel : BaseViewModel
    {
        IGameDealApiService service;
        IConnectivity connectivity;

        public SearchViewModel(IGameDealApiService _service, IConnectivity _connectivity)
        {
            service = _service;
            connectivity = _connectivity;
        }

        public ObservableCollection<GameCardsDto> ListSearched { get; } = new ObservableCollection<GameCardsDto>();


        [ObservableProperty]
        SearchedGame? selectedGame;

        partial void OnSelectedGameChanged(SearchedGame? value)
        {
            AppId = value?.ItemId ?? 0;
        }


        [RelayCommand]
        public async Task GetSearchResult()
        {
            if (IsBusy) return;

            if (string.IsNullOrEmpty(GameName))
            {
                await Shell.Current.DisplayAlertAsync("Unfilled Searchbar", "Please fill in the search bar with the gane you want to find.", "Ok");
                return;
            }

            if (connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                await Shell.Current.DisplayAlertAsync("No Internet", "Please connect to the interent!", "Ok");
                return;
            }

            try
            {
                IsBusy = true;
                ListSearched.Clear();

                var list = await service.SearchGamesAsync(GameName);

                if (list == null || list.Count == 0) return;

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
