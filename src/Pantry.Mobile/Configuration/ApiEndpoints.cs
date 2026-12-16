namespace Pantry.Mobile.Configuration;

public static class ApiEndpoints
{
    /// <summary>
    /// Basisadresse der Pantry-API.
    /// Android-Emulator: 10.0.2.2 zeigt auf den Host-Rechner.
    /// iOS-Simulator: localhost.
    /// Auf echten Geräten muss hier die LAN-Adresse des Heimservers eingetragen werden.
    /// </summary>
#if ANDROID
    public const string BaseUrl = "http://10.0.2.2:5080/";
#else
    public const string BaseUrl = "http://localhost:5080/";
#endif

    public const string Health = "health";
}
