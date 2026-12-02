using GameDealApp.Main_Features.ViewModels;

namespace GameDealApp;

public partial class FavoritePage : ContentPage
{
	FavoriteViewModel viewModel;

	public FavoritePage(FavoriteViewModel vm)
	{
		InitializeComponent();
		viewModel = vm;
		BindingContext = vm;
	}

    protected override void OnAppearing()
    {
		base.OnAppearing();
		viewModel.GetFavoriteCommand.Execute(null);
    }
}