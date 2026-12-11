using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GameDealApp.Features.DB;
using GameDealApp.Features.DTO;
using GameDealApp.Features.Service;
using System.Diagnostics;


namespace GameDealApp.Features.ViewModels
{
    [QueryProperty(nameof(AppId), "AppId")]
    public partial class DetailsViewModel : BaseViewModel
    {
        IConnectivity connectivity;
        IGameDealApiService service;
        public FavoriteViewModel fvm { get; }
        FavoriteManager favoriteManager;

        public DetailsViewModel(IGameDealApiService _service, IConnectivity _connectivity, FavoriteManager _favoriteManager, FavoriteViewModel _fvm)
        {
            service = _service;
            connectivity = _connectivity;
            favoriteManager = _favoriteManager;
            fvm = _fvm;
        }

        [ObservableProperty]
        GameDetailsDto? currentDetails;

        protected override async void AppIdChange(int value)
        {
            if (value == 0) return;
            await GetAppDetailsAsync();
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

                

                CurrentDetails = await service.GetGameDetailsAsync(AppId);

                Debug.Print($"Detailed AppID: {CurrentDetails.AppId}");

                if (CurrentDetails == null)
                {
                    await Shell.Current.DisplayAlertAsync("Info is Empty", "Error Occured", "Ok");
                    return;
                }

                Favorite = new FavoriteGame
                {
                    Id = AppId,
                    Name = CurrentDetails.Name,
                    Description = CurrentDetails.ShortDescription,
                    Image = CurrentDetails.HeaderImageUrl,
                    Price = CurrentDetails.CurrentPrice,
                    TimeAdded = DateTime.Now
                };

                

                fvm.Favorite = Favorite;
                fvm.CheckIfFavorite(Favorite.Id);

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
