using CommunityToolkit.Maui;

using Microsoft.Extensions.Logging;

using QrCodeDirectFlow.MVVM.ViewModels;
using QrCodeDirectFlow.MVVM.Views;

namespace QrCodeDirectFlow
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
#endif

            builder.Services.AddTransient<GenerateQrCodeViewModel>();
            builder.Services.AddTransient<GenerateQrCodeView>();

            return builder.Build();
        }
    }
}
