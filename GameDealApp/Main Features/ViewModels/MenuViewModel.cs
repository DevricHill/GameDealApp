using CommunityToolkit.Mvvm.Input;
using GameDealApp.Main_Features.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameDealApp.Main_Features.ViewModels
{
    public partial class MenuViewModel : BaseViewModel
    {

        [RelayCommand]
        async Task GoToFeaturedAsync()
        { 
            await Shell.Current.GoToAsync(nameof(FeaturedPage), true);
        }

        [RelayCommand]
        async Task GoToSearchAsync()
        {
            await Shell.Current.GoToAsync(nameof(SearchPage), true);
        }

        [RelayCommand]
        async Task GoToFavoriteAsync()
        {
            await Shell.Current.GoToAsync(nameof(FavoritePage), true);
        }

    }
}
