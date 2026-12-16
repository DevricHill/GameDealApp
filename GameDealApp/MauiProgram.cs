using CommunityToolkit.Maui;
using GameDealApp.Features.DB;
using GameDealApp.Features.Service;
using GameDealApp.Features.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace GameDealApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder.UseMauiApp<App>()
                .UseMauiCommunityToolkitMediaElement(isAndroidForegroundServiceEnabled: false)
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            string baseUrl = DeviceInfo.Platform == DevicePlatform.Android
            ? "http://10.0.2.2:5257/api/"
            : "http://localhost:5257/api/";

            builder.Services.AddSingleton(sp => new HttpClient
            {
                BaseAddress = new Uri(baseUrl),
                Timeout = TimeSpan.FromSeconds(15)
            });


            builder.Services.AddSingleton<IGameApiService, GameService>();
            builder.Services.AddSingleton<IDealsApiService, GameService>();
            builder.Services.AddSingleton<GameService>();

            builder.Services.AddSingleton<IConnectivity>(Connectivity.Current);
            

            builder.Services.AddSingleton<MenuViewModel>();
            builder.Services.AddTransient<SearchViewModel>();
            builder.Services.AddSingleton<SteamViewModel>();
            builder.Services.AddSingleton<BaseViewModel>();
            builder.Services.AddTransient<DetailsViewModel>();
            builder.Services.AddSingleton<FavoriteViewModel>();
            

            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddTransient<SearchPage>();
            builder.Services.AddTransient<DetailsPage>();
            builder.Services.AddSingleton<FeaturedPage>();
            builder.Services.AddSingleton<FavoritePage>();

            
            builder.Services.AddSingleton<FavoriteManager>();
            builder.Services.AddDbContext<GameContext>();

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<GameContext>();

                try
                {
                    db.Database.EnsureCreated();
                    System.Diagnostics.Debug.WriteLine($"DB PATH: {db.Database.GetDbConnection().DataSource}");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"DB INIT FAILED:\n{ex}");
                }

            }// creates game.db + tables in AppDataDirectory

            

            return app;
        }
    }
}
