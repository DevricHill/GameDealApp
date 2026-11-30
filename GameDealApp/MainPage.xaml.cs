using GameDealApp.Main_Features.ViewModels;

namespace GameDealApp
{
    public partial class MainPage : ContentPage
    {

        public MainPage(MenuViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }
    }
}
