namespace Pantry.Mobile.Services;

public interface IApiClient
{
    Task<bool> IsReachableAsync(CancellationToken cancellationToken = default);
}
