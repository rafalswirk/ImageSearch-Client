using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using ImageSearchClient.Models.Api;
using ImageSearchClient.Services;

namespace ImageSearchClient.PageModels;

public class PhotoSearchPageModel : ObservableObject
{
    private readonly IPhotoSearchService _photoSearchService;
    private const string ServerUrlPreferenceKey = "ServerUrl";

    private string _serverUrl = Consts.DefaultServerUrl;
    private bool _isServerOnline;
    private bool _isBusy;
    private string _statusMessage = "Ready";
    private string _selectedMatcher = "phash";
    private int _topK = 5;
    private int? _threshold;
    private ImageSource? _capturedImage;
    private string? _currentSearchId;
    private SearchResponse? _lastSearchResponse;
    private ObservableCollection<SearchResultItem> _searchResults = new();
    private SearchResultItem? _selectedResult;

    public string ServerUrl
    {
        get => _serverUrl;
        set
        {
            if (SetProperty(ref _serverUrl, value))
            {
                // Save to preferences whenever the URL changes
                Preferences.Default.Set(ServerUrlPreferenceKey, value);
            }
        }
    }

    public bool IsServerOnline
    {
        get => _isServerOnline;
        set => SetProperty(ref _isServerOnline, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    public string SelectedMatcher
    {
        get => _selectedMatcher;
        set => SetProperty(ref _selectedMatcher, value);
    }

    public int TopK
    {
        get => _topK;
        set => SetProperty(ref _topK, value);
    }

    public int? Threshold
    {
        get => _threshold;
        set => SetProperty(ref _threshold, value);
    }

    public ImageSource? CapturedImage
    {
        get => _capturedImage;
        set => SetProperty(ref _capturedImage, value);
    }

    public string? CurrentSearchId
    {
        get => _currentSearchId;
        set => SetProperty(ref _currentSearchId, value);
    }

    public SearchResponse? LastSearchResponse
    {
        get => _lastSearchResponse;
        set => SetProperty(ref _lastSearchResponse, value);
    }

    public ObservableCollection<SearchResultItem> SearchResults
    {
        get => _searchResults;
        set => SetProperty(ref _searchResults, value);
    }

    public SearchResultItem? SelectedResult
    {
        get => _selectedResult;
        set => SetProperty(ref _selectedResult, value);
    }

    public ICommand CheckServerCommand { get; }
    public ICommand TakePhotoCommand { get; }
    public ICommand PickPhotoCommand { get; }
    public ICommand ViewExifCommand { get; }
    public ICommand ViewVisualizationCommand { get; }

    public PhotoSearchPageModel(IPhotoSearchService photoSearchService)
    {
        _photoSearchService = photoSearchService;

        // Load saved server URL from preferences, or use default
        _serverUrl = Preferences.Default.Get(ServerUrlPreferenceKey, Consts.DefaultServerUrl);

        CheckServerCommand = new Command(async () => await CheckServerAsync());
        TakePhotoCommand = new Command(async () => await TakePhotoAsync());
        PickPhotoCommand = new Command(async () => await PickPhotoAsync());
        ViewExifCommand = new Command<SearchResultItem>(async (item) => await ViewExifAsync(item));
        ViewVisualizationCommand = new Command<SearchResultItem>(async (item) => await ViewVisualizationAsync(item));
    }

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

            // Submit image to backend
            StatusMessage = "Submitting search...";
            memoryStream.Position = 0;
            
            var submitResponse = await _photoSearchService.SubmitImageAsync(
                memoryStream,
                photo.FileName,
                SelectedMatcher,
                TopK,
                Threshold
            );

            if (submitResponse == null || string.IsNullOrWhiteSpace(submitResponse.JobId))
            {
                StatusMessage = "Failed to submit search";
                return;
            }

            StatusMessage = submitResponse.Message;

            // Poll for job completion
            SearchStatusResponse? statusResponse = null;
            while (true)
            {
                statusResponse = await _photoSearchService.GetSearchStatusAsync(submitResponse.JobId);

                if (statusResponse == null)
                {
                    StatusMessage = "Failed to get search status";
                    return;
                }

                StatusMessage = $"Status: {statusResponse.Status}";

                if (string.Equals(statusResponse.Status, "completed", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }

                if (string.Equals(statusResponse.Status, "failed", StringComparison.OrdinalIgnoreCase))
                {
                    StatusMessage = $"Search failed: {statusResponse.Error ?? "Unknown error"}";
                    return;
                }

                await Task.Delay(TimeSpan.FromSeconds(2));
            }

            // Get search_id from the status response (available when completed)
            if (string.IsNullOrWhiteSpace(statusResponse.SearchId))
            {
                StatusMessage = "No search ID returned from completed job";
                return;
            }

            CurrentSearchId = statusResponse.SearchId;

            // Get the results
            StatusMessage = "Retrieving results...";
            var response = await _photoSearchService.GetSearchResultAsync(submitResponse.JobId);

            if (response != null)
            {
                LastSearchResponse = response;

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
                        SearchId = statusResponse.SearchId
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

public class SearchResultItem : ObservableObject
{
    private int _rank;
    private string _name = string.Empty;
    private string _path = string.Empty;
    private double _score;
    private string _searchId = string.Empty;
    private ImageSource? _visualizationImage;

    public int Rank
    {
        get => _rank;
        set => SetProperty(ref _rank, value);
    }

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public string Path
    {
        get => _path;
        set => SetProperty(ref _path, value);
    }

    public double Score
    {
        get => _score;
        set => SetProperty(ref _score, value);
    }

    public string SearchId
    {
        get => _searchId;
        set => SetProperty(ref _searchId, value);
    }

    public ImageSource? VisualizationImage
    {
        get => _visualizationImage;
        set => SetProperty(ref _visualizationImage, value);
    }
}
