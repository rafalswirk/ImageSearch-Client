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
            builder.Services.AddSingleton<Services.PhotoSearchService>();
            builder.Services.AddSingleton<PageModels.PhotoSearchPageModel>();
            builder.Services.AddSingleton<Pages.PhotoSearchPage>();

            return builder.Build();
        }
    }
}
