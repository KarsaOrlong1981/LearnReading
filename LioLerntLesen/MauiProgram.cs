using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Media;
using LioLerntLesen.Interfaces;
using LioLerntLesen.Services;
using LioLerntLesen.ViewModels;
using Microsoft.Extensions.Logging;
using Plugin.Maui.Audio;

namespace LioLerntLesen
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
                    fonts.AddFont("MinecraftStandard.otf", "MinecraftStandard");
                    fonts.AddFont("MinecraftStandardBold.otf", "MinecraftStandardBold");
                });
            builder.Services.AddSingleton<NavigationBarViewModel>();
            builder.Services.AddSingleton<ISpeechToText>(SpeechToText.Default);
            builder.Services.AddSingleton<IReconizeWordService, ReconizeWordService>();
            builder.Services.AddSingleton<IShellNavigationService, ShellNavigationService>();
            builder.Services.AddTransient<MainViewModel>();
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddSingleton(AudioManager.Current);

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
