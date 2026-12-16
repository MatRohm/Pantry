namespace Pantry.Mobile.Configuration;

public static class ApiEndpoints
{
    /// <summary>
    /// Base address of the Pantry API.
    /// Android emulator: 10.0.2.2 points at the host machine.
    /// iOS simulator: localhost.
    /// On physical devices the LAN address of the home server must be entered here.
    /// </summary>
#if ANDROID
    public const string BaseUrl = "http://10.0.2.2:5080/";
#else
    public const string BaseUrl = "http://localhost:5080/";
#endif

    public const string Health = "health";
}
