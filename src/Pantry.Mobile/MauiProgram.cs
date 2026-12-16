using Microsoft.Extensions.Logging;
using Pantry.Mobile.Views;

namespace Pantry.Mobile;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder.UseMauiApp<App>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        builder.Services.AddSingleton(_ => new HttpClient
        {
            BaseAddress = new Uri(Configuration.ApiEndpoints.BaseUrl),
            Timeout = TimeSpan.FromSeconds(10)
        });

        builder.Services.AddSingleton<Services.IApiClient, Services.ApiClient>();
        builder.Services.AddSingleton<ViewModels.MainViewModel>();
        builder.Services.AddSingleton<MainPage>();
        builder.Services.AddSingleton<AppShell>();

        return builder.Build();
    }
}
