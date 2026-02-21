namespace ImageSearchClient;

public static class Consts
{
    /// <summary>
    /// Default backend server URL.
    /// 
    /// Options:
    /// - Windows/Local development: http://127.0.0.1:8000 or http://localhost:8000 (current default)
    /// - Android Emulator: http://10.0.2.2:8000 (maps to host machine's localhost)
    /// - Physical device (same network): http://192.168.x.x:8000 (your machine's local IP)
    /// - Production/Remote: https://api.yourdomain.com or http://your-server-ip:8000
    /// </summary>
    public const string DefaultServerUrl = "http://127.0.0.1:8000";
}
