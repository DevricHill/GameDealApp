using CommunityToolkit.Mvvm.Input;

namespace GameDealApp.Features.ViewModels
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
