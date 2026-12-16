using Pantry.Mobile.Configuration;

namespace Pantry.Mobile.Services;

public sealed class ApiClient(HttpClient httpClient) : IApiClient
{
    public async Task<bool> IsReachableAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await httpClient.GetAsync(ApiEndpoints.Health, cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException)
        {
            return false;
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            // HttpClient-Timeout, keine bewusste Abbruch-Anforderung.
            return false;
        }
    }
}
