# Additional Configuration Examples

## Updating Default Server URL

The default server URL (`http://127.0.0.1:8000`) is for **local development only**. 

For production or remote servers, update it in `PhotoSearchPageModel.cs`:

```csharp
[ObservableProperty]
private string _serverUrl = "http://your-server-ip:8000";  // Or https://api.yourdomain.com
```

## Deployment Scenarios

### Local Development
```csharp
// Android Emulator
private string _serverUrl = "http://10.0.2.2:8000";

// Physical device on same network
private string _serverUrl = "http://192.168.1.100:8000";
```

### Remote/Production Server
```csharp
// Remote server with static IP
private string _serverUrl = "http://203.0.113.10:8000";

// Domain with HTTPS
private string _serverUrl = "https://api.photorecognition.com";
```

### Cloud Hosting
```csharp
// AWS/Azure/GCP
private string _serverUrl = "https://your-instance.cloud-provider.com";
```

## Network Configuration Tips

### Android Network Security Configuration

For development, if you need to allow HTTP (non-HTTPS) connections, the app already has the necessary permissions. However, if you encounter network security issues on Android 9+, you may need to add a network security configuration.

Create `Platforms/Android/Resources/xml/network_security_config.xml`:

```xml
<?xml version="1.0" encoding="utf-8"?>
<network-security-config>
    <base-config cleartextTrafficPermitted="true">
        <trust-anchors>
            <certificates src="system" />
        </trust-anchors>
    </base-config>
</network-security-config>
```

Then update `AndroidManifest.xml`:

```xml
<application 
    android:allowBackup="true" 
    android:icon="@mipmap/appicon" 
    android:roundIcon="@mipmap/appicon_round" 
    android:supportsRtl="true"
    android:networkSecurityConfig="@xml/network_security_config">
</application>
```

### Finding Your Local IP Address

**Windows:**
```bash
ipconfig
# Look for "IPv4 Address" under your active network adapter
```

**Mac/Linux:**
```bash
ifconfig
# or
ip addr show
```

**Quick Test:**
```bash
# Test backend accessibility from client device/network
curl http://YOUR-SERVER-IP:8000/health
```

## Customizing Search Parameters

### Preset Configurations

You can add preset configurations for different scenarios:

```csharp
// In PhotoSearchPageModel.cs

[RelayCommand]
private void UsePhashPreset()
{
    SelectedMatcher = "phash";
    TopK = 10;
    Threshold = null;
}

[RelayCommand]
private void UseSiftPreset()
{
    SelectedMatcher = "sift";
    TopK = 5;
    Threshold = 85;
}
```

## Testing Tips

### 1. Local Development with Android Emulator

```bash
# Start your backend on development machine
python your_backend_server.py

# In the app, use: http://10.0.2.2:8000
```

### 2. Local Development with Physical Device

```bash
# Start backend on your development machine
# Ensure both devices are on same WiFi
# Find your machine's local IP (ipconfig/ifconfig)
# Use your computer's local IP: http://192.168.x.x:8000
```

### 3. Test Backend Connectivity

```bash
# From your device's browser, navigate to backend docs:
http://YOUR-SERVER-IP:8000/docs

# You should see the FastAPI docs page if accessible
```

## Common Deployment Scenarios

### Scenario 1: Local Development - Same Network
- **Backend**: Runs on development machine (e.g., `192.168.1.100`)
- **Client**: Physical Android phone on same WiFi
- **URL**: `http://192.168.1.100:8000`
- **Firewall**: Allow port 8000 on development machine

### Scenario 2: Local Development - Emulator
- **Backend**: Runs on development machine (localhost)
- **Client**: Android Emulator on same machine
- **URL**: `http://10.0.2.2:8000` (emulator's special alias for host localhost)
- **Firewall**: No configuration needed

### Scenario 3: Remote Server
- **Backend**: Runs on remote server/VPS (e.g., DigitalOcean, AWS EC2)
- **Client**: Any device with internet access
- **URL**: `http://203.0.113.10:8000` or `https://api.yourdomain.com`
- **Security**: Use HTTPS in production, configure CORS on backend

### Scenario 4: Cloud Hosting (AWS/Azure/GCP)
- **Backend**: Deployed to cloud platform
- **Client**: Any device with internet access
- **URL**: `https://your-app.azurewebsites.net` or cloud provider's endpoint
- Device: Any
- Consider HTTPS for security
- May need to update CORS settings on backend

## Performance Optimization

### Large Image Handling

If you need to resize images before uploading:

```csharp
// In PhotoSearchService.cs, before uploading:

private async Task<Stream> ResizeImageIfNeeded(Stream imageStream, int maxWidth = 1920, int maxHeight = 1080)
{
    // Use Microsoft.Maui.Graphics to resize if needed
    // This reduces upload time and backend processing
}
```

### Caching Results

To cache recent searches locally:

```csharp
// Add to PhotoSearchPageModel.cs

private Dictionary<string, SearchResponse> _searchCache = new();

private void CacheSearchResponse(string imageHash, SearchResponse response)
{
    if (_searchCache.Count > 10)
        _searchCache.Remove(_searchCache.Keys.First());
    
    _searchCache[imageHash] = response;
}
```

## Debugging

Enable detailed logging:

```csharp
// In MauiProgram.cs
builder.Logging.AddDebug();
builder.Services.AddLogging(configure => 
{
    configure.AddDebug();
    configure.SetMinimumLevel(LogLevel.Debug);
});

// In PhotoSearchService.cs, inject ILogger:
private readonly ILogger<PhotoSearchService> _logger;

public PhotoSearchService(ILogger<PhotoSearchService> logger)
{
    _logger = logger;
    _httpClient = new HttpClient();
}
```

## Security Considerations

### For Production:

1. **Use HTTPS**: Always use secure connections in production
2. **API Keys**: Add authentication headers if your backend requires them
3. **Input Validation**: The app already validates inputs, but ensure backend does too
4. **Rate Limiting**: Backend should implement rate limiting
5. **File Size Limits**: Consider adding client-side file size checks

### Adding API Key Support:

```csharp
// In PhotoSearchService.cs

public string? ApiKey { get; set; }

public PhotoSearchService()
{
    _httpClient = new HttpClient();
    
    // Add default headers
    if (!string.IsNullOrEmpty(ApiKey))
    {
        _httpClient.DefaultRequestHeaders.Add("X-API-Key", ApiKey);
    }
}
```
