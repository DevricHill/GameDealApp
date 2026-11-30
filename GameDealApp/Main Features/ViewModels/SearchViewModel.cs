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

        [ObservableProperty]
        public string? gameName;

        public ObservableCollection<SearchedGame> ListSearched { get; } = new ObservableCollection<SearchedGame>();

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

                if (list == null || list.Count == 0) return;

                foreach (var item in list)
                    ListSearched.Add(item);

            }
            catch (Exception ex)
            {
               
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
