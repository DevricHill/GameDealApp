using GameDealApp.Main_Features.ViewModels;

namespace GameDealApp;

public partial class SearchPage : ContentPage
{
	public SearchPage(SearchViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}