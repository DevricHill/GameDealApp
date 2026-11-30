using CommunityToolkit.Maui;
using GameDealApp.Main_Features.Services;
using GameDealApp.Main_Features.ViewModels;
using Microsoft.Extensions.Logging;

namespace GameDealApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkitMediaElement(isAndroidForegroundServiceEnabled: false)
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif
            builder.Services.AddSingleton<IConnectivity>(Connectivity.Current);

            builder.Services.AddSingleton<BaseViewModel>();
            builder.Services.AddSingleton<MenuViewModel>();
            builder.Services.AddSingleton<SteamViewModel>();
            builder.Services.AddSingleton<DetailsViewModel>();
            builder.Services.AddSingleton<SearchViewModel>();

            builder.Services.AddSingleton<SteamServices>();
            builder.Services.AddSingleton<AppDetailsService>();
            builder.Services.AddSingleton<SearchService>();

            builder.Services.AddSingleton<HttpClient>();

            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddSingleton<DetailsPage>();
            builder.Services.AddSingleton<FeaturedPage>();
            

            return builder.Build();
        }
    }
}
