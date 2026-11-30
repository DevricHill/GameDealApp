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
            builder.Services.AddSingleton<HttpClient>();

            builder.Services.AddSingleton<MenuViewModel>();
            builder.Services.AddTransient<SearchViewModel>();
            builder.Services.AddSingleton<SteamViewModel>();
            builder.Services.AddSingleton<BaseViewModel>();
            builder.Services.AddTransient<DetailsViewModel>();
            

            builder.Services.AddSingleton<SteamServices>();
            builder.Services.AddSingleton<AppDetailsService>();
            builder.Services.AddSingleton<SearchService>();

           

            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddTransient<SearchPage>();
            builder.Services.AddTransient<DetailsPage>();
            builder.Services.AddSingleton<FeaturedPage>();

            

            return builder.Build();
        }
    }
}
