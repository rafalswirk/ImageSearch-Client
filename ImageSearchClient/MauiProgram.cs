using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;

namespace ImageSearchClient
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
            builder.Logging.AddDebug();
            builder.Services.AddLogging(configure => configure.AddDebug());
#endif

            // Photo Search Services
            // Choose implementation: HttpClient (most reliable), Flurl, or RestSharp
            // Uncomment the one you want to use:

            builder.Services.AddSingleton<Services.IPhotoSearchService, Services.PhotoSearchServiceFlurl>();
            
            builder.Services.AddSingleton<PageModels.LoginPageModel>();
            builder.Services.AddSingleton<Pages.LoginPage>();
            
            builder.Services.AddSingleton<PageModels.PhotoSearchPageModel>();
            builder.Services.AddSingleton<Pages.PhotoSearchPage>();
            builder.Services.AddSingleton<PageModels.PhotoSearchResultsPageModel>();
            builder.Services.AddTransient<Pages.PhotoSearchResultsPage>();

            return builder.Build();
        }
    }
}
