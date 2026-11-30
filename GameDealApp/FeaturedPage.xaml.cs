using GameDealApp.Main_Features.ViewModels;

namespace GameDealApp;

public partial class FeaturedPage : ContentPage
{
	public FeaturedPage(SteamViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}