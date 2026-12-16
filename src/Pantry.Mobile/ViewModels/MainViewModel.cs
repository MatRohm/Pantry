using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Pantry.Mobile.Configuration;
using Pantry.Mobile.Services;

namespace Pantry.Mobile.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IApiClient _apiClient;

    public MainViewModel(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public string ApiBaseUrl => ApiEndpoints.BaseUrl;

    [ObservableProperty]
    private string _statusMessage = "Noch nicht geprüft.";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CheckApiCommand))]
    private bool _isChecking;

    [RelayCommand(CanExecute = nameof(CanCheckApi))]
    private async Task CheckApiAsync()
    {
        IsChecking = true;

        try
        {
            var isReachable = await _apiClient.IsReachableAsync();

            StatusMessage = isReachable
                ? $"API erreichbar um {DateTime.Now:HH:mm:ss}."
                : "API nicht erreichbar. Läuft der Server?";
        }
        finally
        {
            IsChecking = false;
        }
    }

    private bool CanCheckApi() => !IsChecking;
}
