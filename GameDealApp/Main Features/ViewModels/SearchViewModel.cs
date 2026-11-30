using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GameDealApp.Main_Features.Models;
using GameDealApp.Main_Features.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Text;

namespace GameDealApp.Main_Features.ViewModels
{
    public partial class SearchViewModel : BaseViewModel
    {
        SearchService service;

        public SearchViewModel(SearchService _service)
        {
            service = _service;
        }

        public ObservableCollection<SearchedGame> ListSearched { get; } = new ObservableCollection<SearchedGame>();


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
            if (string.IsNullOrEmpty(GameName)) return;

            try
            {
                IsBusy = true;
                ListSearched.Clear();

                var list = await service.GetSteamSearchedGamesAsync(GameName);
                await Task.Delay(2000); 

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
        async Task GoToDetailsAsync()
        {
            if (AppId == 0) return;

            
            await Shell.Current.GoToAsync(nameof(DetailsPage), true, new Dictionary<string, object>
            {
                { "AppId", AppId }
            });
        }

    }
}
