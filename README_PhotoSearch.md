# Photo Search Client Application

A .NET MAUI cross-platform application for searching photos using your backend image matching service.

## Features

- ✅ **Photo Capture**: Take photos directly with your device camera
- ✅ **Photo Selection**: Pick images from your device gallery
- ✅ **Image Search**: Upload photos to backend for matching
- ✅ **Multiple Matchers**: Support for both `phash` and `sift` algorithms
- ✅ **EXIF Data**: View detailed EXIF information for matched results
- ✅ **Visualization**: Display match visualizations from the backend
- ✅ **Configurable**: Adjust server URL, top K results, and threshold settings

## Setup Instructions

### 1. Android Permissions

The app is already configured with the necessary Android permissions:
- `CAMERA` - for taking photos
- `READ_MEDIA_IMAGES` - for accessing photos on Android 13+
- `READ_EXTERNAL_STORAGE` - for older Android versions
- `INTERNET` - for backend communication

### 2. Backend Configuration

**Default Server URL**: `http://127.0.0.1:8000` *(for local development only)*

The backend server can be hosted anywhere. Configure the connection based on your deployment scenario:

1. **For Local Development (Android Emulator):**
   - Use `http://10.0.2.2:8000` (this maps to localhost on your development machine)
   - Backend runs on your development computer

2. **For Local Development (Physical Android Device):**
   - Ensure your device is on the same network as your development machine
   - Use your computer's local IP address: `http://192.168.x.x:8000`
   - Find your IP using `ipconfig` (Windows) or `ifconfig` (Mac/Linux)

3. **For Production/Remote Server:**
   - Use your server's public IP or domain: `http://your-server.com:8000` or `https://api.your-domain.com`
   - Configure it in the app UI before searching
   - Consider using HTTPS for secure communication

4. **For Cloud Deployment:**
   - AWS/Azure/GCP: Use the provided endpoint URL
   - Example: `https://api.yourdomain.com` or `https://your-instance.cloud-provider.com:8000`

### 3. Backend Server

Make sure your backend server is running and accessible before using the app.

**For local development:**
```bash
# Start your backend server on your development machine
python your_backend_server.py

# Verify it's running (on the machine where backend is hosted)
curl http://localhost:8000/health
```

**For remote/production:**
```bash
# Verify server is accessible from your network
curl http://YOUR-SERVER-IP:8000/health
```

## How to Use

### Step 1: Configure Server Connection

1. Open the app and navigate to **Photo Search**
2. Enter your backend server URL in the "Server Configuration" section
3. Tap **Check Connection** to verify the server is online
4. The indicator will turn **green** when connected

### Step 2: Configure Search Settings

- **Matcher Type**: Choose between `phash` or `sift`
  - `phash`: Perceptual hash matching (fast, good for similar images)
  - `sift`: SIFT feature matching (more accurate, slower)
- **Top Results**: Number of matches to return (1-20)
- **Threshold**: Optional threshold override (leave empty for defaults)

### Step 3: Capture or Select Photo

- **Take Photo**: Opens camera to capture a new photo
- **Pick from Gallery**: Select an existing photo from your device

### Step 4: View Results

After processing, you'll see:
- **Rank**: Position in match results (1 = best match)
- **Score**: Match confidence score
- **File Path**: Location of the matched file

### Step 5: View Details

For each result you can:
- **View EXIF**: Display camera and timestamp information
- **Visualization**: Load and display the match visualization from the backend

## Architecture

```
ImageSearchClient/
├── Models/
│   └── SearchResult.cs          # API response models
├── Services/
│   └── PhotoSearchService.cs    # Backend API communication
├── PageModels/
│   └── PhotoSearchPageModel.cs  # MVVM ViewModel
├── Pages/
│   └── PhotoSearchPage.xaml     # UI Layout
├── Converters/
│   └── ValueConverters.cs       # UI value converters
└── Platforms/
    └── Android/
        └── AndroidManifest.xml  # Android permissions
```

## API Integration

The app integrates with the following backend endpoints:

- `GET /health` - Check server status
- `POST /search` - Upload and search for image matches
- `GET /search/{search_id}/info` - Get search metadata
- `GET /search/{search_id}/exif/{rank}` - Get EXIF data for a result
- `GET /visualize/{search_id}/{rank}` - Get visualization image

## Troubleshooting

### Connection Issues

**Problem**: "Server is offline" message
- ✅ Verify backend is running: `curl http://YOUR-SERVER:8000/health` (replace with your server address)
- ✅ Check firewall settings allow connections on port 8000
- ✅ For local development with physical devices, ensure same network
- ✅ For local development with Android emulator, use `10.0.2.2` instead of `127.0.0.1`
- ✅ For remote servers, ensure the server is publicly accessible or on a VPN

### Camera Not Working

**Problem**: Camera won't open
- ✅ Grant camera permissions in device settings
- ✅ Restart the app after granting permissions
- ✅ Try "Pick from Gallery" as an alternative

### Search Fails

**Problem**: "Search failed" error
- ✅ Check backend logs for errors
- ✅ Verify image format is supported (JPEG recommended)
- ✅ Ensure backend has photo database populated
- ✅ Try with a different matcher type

### No Results Found

**Problem**: Search returns empty results
- ✅ Lower the threshold value
- ✅ Try different matcher (phash vs sift)
- ✅ Verify backend database has indexed images
- ✅ Check backend success rate in response

## Development Notes

### Extending the App

To add new features:

1. **Add new API endpoints** in `PhotoSearchService.cs`
2. **Create models** for new response types in `Models/`
3. **Update ViewModel** in `PhotoSearchPageModel.cs`
4. **Update UI** in `PhotoSearchPage.xaml`

### MVVM Pattern

The app uses classic MVVM pattern with `INotifyPropertyChanged`:
- Properties with backing fields and `SetProperty` helper
- `ICommand` properties for button commands
- Data binding in XAML

### Architecture Pattern

- **Models**: API response models using C# records
- **Services**: HTTP communication with Flurl.Http
- **PageModels**: ViewModels implementing INotifyPropertyChanged
- **Pages**: XAML views with data binding

## Requirements

- .NET 10 SDK
- .NET MAUI workload
- Android SDK (for Android deployment)
- Backend server running on accessible network

## License

(Add your license information here)
