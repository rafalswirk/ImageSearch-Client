using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using ImageSearchClient.Models.Api;
using ImageSearchClient.Services;

namespace ImageSearchClient.PageModels;

public class PhotoSearchPageModel : ObservableObject
{
    private const string SearchPageRoute = "///photosearchresults";
    private readonly IPhotoSearchService _photoSearchService;
    private bool _isBusy;
    private string _statusMessage = "Ready";
    private string _selectedMatcher = "phash";
    private int _topK = 5;
    private int? _threshold;
    private ImageSource? _capturedImage;
    private string? _currentJobId;
    public string? _currentSearchId;
    private SearchResponse? _lastSearchResponse;
    private ObservableCollection<SearchResultItem> _searchResults = new();
    private SearchResultItem? _selectedResult;
    private FileResult? _lastPhoto;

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

    public string? CurrentJobId
    {
        get => _currentJobId;
        set => SetProperty(ref _currentJobId, value);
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

    public ICommand LoadRecentJobsCommand { get; }
    public ICommand TakePhotoCommand { get; }
    public ICommand PickPhotoCommand { get; }
    public ICommand SearchPhotoCommand { get; }

    public PhotoSearchPageModel(IPhotoSearchService photoSearchService)
    {
        _photoSearchService = photoSearchService;

        LoadRecentJobsCommand = new Command(async () => await LoadRecentJobsAsync());
        TakePhotoCommand = new Command(async () => await TakePhotoAsync());
        PickPhotoCommand = new Command(async () => await PickPhotoAsync());
        SearchPhotoCommand = new Command(async () => await SearchPhotoAsync());
    }

    public async Task LoadRecentJobsAsync(int limit = 1)
    {
        if (IsBusy)
        {
            return;
        }

        try
        {
            IsBusy = true;
            StatusMessage = "Loading recent jobs...";

            var recentJobs = await _photoSearchService.GetRecentJobsAsync(limit);
            var latestJob = recentJobs?.Jobs.FirstOrDefault();

            if (latestJob == null)
            {
                StatusMessage = "No recent jobs found";
                return;
            }

            CurrentJobId = latestJob.JobId;
            CurrentSearchId = latestJob.SearchId;

            StatusMessage = string.IsNullOrWhiteSpace(latestJob.SearchId)
                ? $"Loaded job {latestJob.JobId} (Status: {latestJob.Status})"
                : $"Loaded job {latestJob.JobId} (Search ID: {latestJob.SearchId})";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Failed to load recent jobs: {ex.Message}";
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
            if (MediaPicker.Default.IsCaptureSupported)
            {
                _lastPhoto = await MediaPicker.Default.CapturePhotoAsync();
                if (_lastPhoto != null)
                {
                    var stream = await _lastPhoto.OpenReadAsync();
                    var memoryStream = new MemoryStream();
                    await stream.CopyToAsync(memoryStream);
                    memoryStream.Position = 0;
                    CapturedImage = ImageSource.FromStream(() =>
                    {
                        var displayStream = new MemoryStream(memoryStream.ToArray());
                        return displayStream;
                    });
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
            _lastPhoto = await MediaPicker.Default.PickPhotoAsync();
            if (_lastPhoto != null)
            {
                var stream = await _lastPhoto.OpenReadAsync();
                var memoryStream = new MemoryStream();
                await stream.CopyToAsync(memoryStream);
                memoryStream.Position = 0;
                CapturedImage = ImageSource.FromStream(() =>
                {
                    var displayStream = new MemoryStream(memoryStream.ToArray());
                    return displayStream;
                });
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Photo selection failed: {ex.Message}";
        }
    }

    private async Task SearchPhotoAsync()
    {
        if (_lastPhoto != null)
        {
            var submitted = await ProcessPhotoAsync(_lastPhoto);
            if (submitted)
            {
                await Shell.Current.GoToAsync(SearchPageRoute, animate: true);
            }
        }
        else
        {
            StatusMessage = "No photo to search. Please take or pick a photo first.";
        }
    }

    private async Task<bool> ProcessPhotoAsync(FileResult photo)
    {
        try
        {
            IsBusy = true;
            StatusMessage = "Processing image...";

            var stream = await photo.OpenReadAsync();
            var memoryStream = new MemoryStream();
            await stream.CopyToAsync(memoryStream);
            memoryStream.Position = 0;
            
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
                return false;
            }

            CurrentJobId = submitResponse.JobId;
            CurrentSearchId = null;
            LastSearchResponse = null;
            SearchResults.Clear();

            StatusMessage = string.IsNullOrWhiteSpace(submitResponse.Message)
                ? $"Submitted job: {CurrentJobId}"
                : $"{submitResponse.Message} (Job: {CurrentJobId})";

            return true;
        }
        catch (Exception ex)
        {
            StatusMessage = $"Search failed: {ex.Message}";
            return false;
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
