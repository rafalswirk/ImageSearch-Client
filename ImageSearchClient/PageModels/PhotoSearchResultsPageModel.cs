using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using ImageSearchClient.Models.Api;
using ImageSearchClient.Services;

namespace ImageSearchClient.PageModels;

public class PhotoSearchResultsPageModel : ObservableObject
{
    private readonly PhotoSearchPageModel _photoSearchPageModel;
    private readonly IPhotoSearchService _photoSearchService;
    private bool _isBusy;
    private string _statusMessage = "Ready";

    public PhotoSearchResultsPageModel(PhotoSearchPageModel photoSearchPageModel, IPhotoSearchService photoSearchService)
    {
        _photoSearchPageModel = photoSearchPageModel;
        _photoSearchService = photoSearchService;

        CheckStatusCommand = new Command(async () => await CheckStatusAsync());
        GetResultsCommand = new Command(async () => await GetResultsAsync());
        ViewExifCommand = new Command<SearchResultItem>(async (item) => await ViewExifAsync(item));
        ViewVisualizationCommand = new Command<SearchResultItem>(async (item) => await ViewVisualizationAsync(item));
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

    public string? CurrentJobId => _photoSearchPageModel.CurrentJobId;
    public string? CurrentSearchId => _photoSearchPageModel.CurrentSearchId;
    public ObservableCollection<SearchResultItem> SearchResults => _photoSearchPageModel.SearchResults;
    public bool CanUseJobActions => !IsBusy && !string.IsNullOrWhiteSpace(CurrentJobId);

    public ICommand CheckStatusCommand { get; }
    public ICommand GetResultsCommand { get; }
    public ICommand ViewExifCommand { get; }
    public ICommand ViewVisualizationCommand { get; }

    private async Task CheckStatusAsync()
    {
        if (string.IsNullOrWhiteSpace(CurrentJobId))
        {
            StatusMessage = "No job id to check";
            return;
        }

        try
        {
            IsBusy = true;
            StatusMessage = "Checking status...";

            var statusResponse = await _photoSearchService.GetSearchStatusAsync(CurrentJobId);

            if (statusResponse == null)
            {
                StatusMessage = "Failed to get search status";
                return;
            }

            if (string.Equals(statusResponse.Status, "completed", StringComparison.OrdinalIgnoreCase))
            {
                _photoSearchPageModel.CurrentSearchId = statusResponse.SearchId;
                StatusMessage = string.IsNullOrWhiteSpace(statusResponse.SearchId)
                    ? "Status: completed"
                    : $"Status: completed (Search ID: {statusResponse.SearchId})";
                return;
            }

            if (string.Equals(statusResponse.Status, "failed", StringComparison.OrdinalIgnoreCase))
            {
                StatusMessage = $"Search failed: {statusResponse.Error ?? "Unknown error"}";
                return;
            }

            StatusMessage = $"Status: {statusResponse.Status}";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Status check failed: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task GetResultsAsync()
    {
        if (string.IsNullOrWhiteSpace(CurrentJobId))
        {
            StatusMessage = "No job id to fetch results";
            return;
        }

        try
        {
            IsBusy = true;
            StatusMessage = "Retrieving results...";

            var response = await _photoSearchService.GetSearchResultAsync(CurrentJobId);

            if (response != null)
            {
                _photoSearchPageModel.CurrentSearchId = response.SearchId;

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
            StatusMessage = $"Failed to get results: {ex.Message}";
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
