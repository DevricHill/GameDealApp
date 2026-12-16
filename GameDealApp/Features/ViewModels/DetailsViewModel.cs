using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GameDealApp.Features.DB;
using GameDealApp.Features.DTO;
using GameDealApp.Features.Service;
using System.Collections.ObjectModel;
using System.Diagnostics;


namespace GameDealApp.Features.ViewModels
{
    [QueryProperty(nameof(AppId), "AppId")]
    public partial class DetailsViewModel : BaseViewModel
    {
        IConnectivity connectivity;
        CancellationTokenSource cts;
        GameService service;
        public FavoriteViewModel fvm { get; }
        FavoriteManager favoriteManager;

        public DetailsViewModel(GameService _service, IConnectivity _connectivity, FavoriteManager _favoriteManager, FavoriteViewModel _fvm)
        {
            service = _service;
            connectivity = _connectivity;
            favoriteManager = _favoriteManager;
            fvm = _fvm;
        }

        private void Canceled()
        {
            cts?.Cancel();
            cts?.Dispose();
            cts = new CancellationTokenSource();
        }

        [ObservableProperty]
        GameDetailsDto? currentDetails;

        [ObservableProperty]
        DealDto? currentDeal;

        public ObservableCollection<StoreMixDetailDto> GameDealsList { get; } = new ObservableCollection<StoreMixDetailDto>();

        protected override async void AppIdChange(int value)
        {
            if (value == 0) return;
            await GetAppDetailsAsync();
            await GetDealsInfoAsync();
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

            Canceled();

            try
            {
                IsBusy = true;

                CurrentDetails = await service.GetGameDetailsAsync(AppId, cts.Token);

                Debug.Print($"Detailed AppID: {CurrentDetails.AppId}");

                if (CurrentDetails == null)
                {
                    await Shell.Current.DisplayAlertAsync("Info is Empty", "Error Occured", "Ok");
                    return;
                }

                if (string.IsNullOrEmpty(CurrentDetails.AgeRestriction))
                {
                    CurrentDetails = new GameDetailsDto
                    (
                        CurrentDetails.AppId,
                        CurrentDetails.Name,
                        CurrentDetails.ShortDescription,
                        CurrentDetails.HeaderImageUrl,
                        CurrentDetails.Genres,
                        CurrentDetails.Categories,
                        CurrentDetails.TrailerUrl,
                        CurrentDetails.ReleaseDate,
                        "Not Rated",
                        CurrentDetails.CurrentPrice,
                        CurrentDetails.HasTrailer,
                        CurrentDetails.TrailerName
                    );
                        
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

        [RelayCommand]
        async Task GetDealsInfoAsync()
        {
            if (IsBusy) return;
            if (AppId == 0) return;
           
            try
            {
                IsBusy = true;
                CurrentDeal = await service.GetDealInfoAsync(CurrentDetails, cts.Token);

                var store = await service.GetStoresAsync(cts.Token);

                GameDealsList.Clear();

                if (store is null || CurrentDeal?.Details is null) return;

                List<StoreMixDetailDto> TempList = new List<StoreMixDetailDto>();

                foreach (var items in store)
                {
                    var stored = CurrentDeal.Details.Deals.Find(id => id.StoreId == items.StoreId);

                    if (stored == null) continue;
                    
                    TempList.Add
                    (
                        new StoreMixDetailDto
                        (
                            new StoreDealDto(stored.StoreId, stored.DealId, stored.Price, stored.RetailPrice, stored.Savings / 100),
                            new GameDealsStoresDto(items.StoreId, items.StoreName, items.IsActive, items.Images),
                            service.StoreLogoUrl(stored.StoreId)
                        )
                    );
                }

                if( CurrentDeal?.Details.CheapestPriceDate is null)
                {
                    CurrentDeal = new DealDto
                    (
                        CurrentDeal.Deals,
                        new GameDealsDetailsDto(CurrentDeal.Details.GameId, CurrentDeal.Details.Title, CurrentDeal.Details.SteamId, CurrentDeal.Details.ThumbnailUrl, null, null, CurrentDeal.Details.Deals),
                        CurrentDeal.Stores
                    );


                } 

                foreach (var item in TempList.OrderBy(p => p.StoreMeta.Price))
                {
                    GameDealsList.Add(item);
                }

            }
            catch (Exception ex){ await Shell.Current.DisplayAlertAsync("Error", $"Error Message: {ex.Message}", "Ok"); }
            finally { IsBusy = false; }
        }

    }
}
