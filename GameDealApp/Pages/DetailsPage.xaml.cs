using GameDealApp.Main_Features.ViewModels;

namespace GameDealApp;

public partial class DetailsPage : ContentPage
{
	public DetailsPage(DetailsViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}