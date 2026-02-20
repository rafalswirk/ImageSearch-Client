using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ImageSearchClient.Models.Api;
using ImageSearchClient.Services;

namespace ImageSearchClient.PageModels;

public partial class PhotoSearchPageModel : ObservableObject
{
    private readonly PhotoSearchService _photoSearchService;

    [ObservableProperty]
    private string _serverUrl = "http://127.0.0.1:8000";

    [ObservableProperty]
    private bool _isServerOnline;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string _statusMessage = "Ready";

    [ObservableProperty]
    private string _selectedMatcher = "phash";

    [ObservableProperty]
    private int _topK = 5;

    [ObservableProperty]
    private int? _threshold;

    [ObservableProperty]
    private ImageSource? _capturedImage;

    [ObservableProperty]
    private string? _currentSearchId;

    [ObservableProperty]
    private SearchResponse? _lastSearchResponse;

    [ObservableProperty]
    private ObservableCollection<SearchResultItem> _searchResults = new();

    [ObservableProperty]
    private SearchResultItem? _selectedResult;

    public PhotoSearchPageModel(PhotoSearchService photoSearchService)
    {
        _photoSearchService = photoSearchService;
    }

    [RelayCommand]
    private async Task CheckServerAsync()
    {
        try
        {
            IsBusy = true;
            StatusMessage = "Checking server...";
            
            _photoSearchService.BaseUrl = ServerUrl;
            IsServerOnline = await _photoSearchService.CheckHealthAsync();
            
            StatusMessage = IsServerOnline ? "Server is online" : "Server is offline";
        }
        catch (Exception ex)
        {
            IsServerOnline = false;
            StatusMessage = $"Error: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task TakePhotoAsync()
    {
        try
        {
            if (!IsServerOnline)
            {
                StatusMessage = "Please check server connection first";
                return;
            }

            if (MediaPicker.Default.IsCaptureSupported)
            {
                var photo = await MediaPicker.Default.CapturePhotoAsync();
                if (photo != null)
                {
                    await ProcessPhotoAsync(photo);
                }
            }
            else
            {
                StatusMessage = "Camera not available";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Photo capture failed: {ex.Message}";
        }
    }

    [RelayCommand]
    private async Task PickPhotoAsync()
    {
        try
        {
            if (!IsServerOnline)
            {
                StatusMessage = "Please check server connection first";
                return;
            }

            var photo = await MediaPicker.Default.PickPhotoAsync();
            if (photo != null)
            {
                await ProcessPhotoAsync(photo);
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Photo selection failed: {ex.Message}";
        }
    }

    private async Task ProcessPhotoAsync(FileResult photo)
    {
        try
        {
            IsBusy = true;
            StatusMessage = "Processing image...";

            // Display the captured image
            var stream = await photo.OpenReadAsync();
            var memoryStream = new MemoryStream();
            await stream.CopyToAsync(memoryStream);
            memoryStream.Position = 0;
            
            CapturedImage = ImageSource.FromStream(() => 
            {
                var displayStream = new MemoryStream(memoryStream.ToArray());
                return displayStream;
            });

            // Send to backend
            StatusMessage = "Searching for matches...";
            memoryStream.Position = 0;
            
            var response = await _photoSearchService.SearchImageAsync(
                memoryStream,
                photo.FileName,
                SelectedMatcher,
                TopK,
                Threshold
            );

            if (response != null)
            {
                LastSearchResponse = response;
                CurrentSearchId = response.SearchId;
                
                SearchResults.Clear();
                int rank = 1;
                foreach (var result in response.Results)
                {
                    SearchResults.Add(new SearchResultItem
                    {
                        Rank = rank++,
                        Name = result.Name,
                        Path = result.Path,
                        Score = result.Score,
                        SearchId = response.SearchId
                    });
                }

                StatusMessage = $"Found {response.Results.Count} matches ({response.SuccessRate:P0} success rate)";
            }
            else
            {
                StatusMessage = "No response from server";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Search failed: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task ViewExifAsync(SearchResultItem? item)
    {
        if (item == null || string.IsNullOrEmpty(CurrentSearchId))
            return;

        try
        {
            IsBusy = true;
            StatusMessage = $"Loading EXIF for {item.Name}...";

            var exif = await _photoSearchService.GetExifDataAsync(CurrentSearchId, item.Rank);
            
            if (exif != null)
            {
                var message = $"Filename: {exif.Filename}\n" +
                             $"Camera: {exif.Camera}\n" +
                             $"Taken At: {exif.TakenAt}";
                
                await Application.Current!.MainPage!.DisplayAlert("EXIF Data", message, "OK");
                StatusMessage = "EXIF data loaded";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Failed to load EXIF: {ex.Message}";
            await Application.Current!.MainPage!.DisplayAlert("Error", ex.Message, "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task ViewVisualizationAsync(SearchResultItem? item)
    {
        if (item == null || string.IsNullOrEmpty(CurrentSearchId))
            return;

        try
        {
            IsBusy = true;
            StatusMessage = $"Loading visualization for {item.Name}...";

            var imageData = await _photoSearchService.GetVisualizationAsync(CurrentSearchId, item.Rank);
            
            if (imageData != null)
            {
                item.VisualizationImage = ImageSource.FromStream(() => new MemoryStream(imageData));
                StatusMessage = "Visualization loaded";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Failed to load visualization: {ex.Message}";
            await Application.Current!.MainPage!.DisplayAlert("Error", ex.Message, "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }
}

public partial class SearchResultItem : ObservableObject
{
    [ObservableProperty]
    private int _rank;

    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string _path = string.Empty;

    [ObservableProperty]
    private double _score;

    [ObservableProperty]
    private string _searchId = string.Empty;

    [ObservableProperty]
    private ImageSource? _visualizationImage;
}
