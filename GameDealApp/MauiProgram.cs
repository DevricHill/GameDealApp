using CommunityToolkit.Maui;
using GameDealApp.DB;
using GameDealApp.Main_Features.Services;
using GameDealApp.Main_Features.ViewModels;
using Microsoft.EntityFrameworkCore;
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
            builder.Services.AddSingleton<FavoriteViewModel>();
            

            builder.Services.AddSingleton<SteamServices>();
            builder.Services.AddSingleton<AppDetailsService>();
            builder.Services.AddSingleton<SearchService>();

           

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
