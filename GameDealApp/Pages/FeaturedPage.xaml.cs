using GameDealApp.Main_Features.ViewModels;

namespace GameDealApp;

public partial class FeaturedPage : ContentPage
{
	readonly SteamViewModel steamViewModel;
	public FeaturedPage(SteamViewModel vm)
	{
		InitializeComponent();
		steamViewModel = vm;
		BindingContext = vm;
	}

    protected override void OnAppearing()
    {
        base.OnAppearing();
		steamViewModel.GetSteamFeaturedResponsesCommand.Execute(null);
    }
}