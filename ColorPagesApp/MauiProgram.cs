using Microsoft.Extensions.Logging;
using System.Globalization;
using ColorPagesApp.Services;

namespace ColorPagesApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var culture = CultureInfo.CurrentUICulture;
            CultureInfo.DefaultThreadCurrentUICulture = culture;

            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            builder.Services.AddMauiBlazorWebView();
            builder.Services.AddSingleton<ColoringPageService>();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}