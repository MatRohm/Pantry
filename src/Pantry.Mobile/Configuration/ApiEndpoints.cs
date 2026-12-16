namespace Pantry.Mobile.Configuration;

public static class ApiEndpoints
{
    /// <summary>
    /// Base address of the Pantry API.
    /// Android emulator: 10.0.2.2 points at the host machine.
    /// On physical devices the LAN address of the home server must be entered here.
    /// </summary>
    public const string BaseUrl = "http://10.0.2.2:5080/";

    public const string Health = "health";
}
