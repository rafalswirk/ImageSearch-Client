using ImageSearchClient.Models.Api;

namespace ImageSearchClient.Services;

public interface IPhotoSearchService
{
    string BaseUrl { get; }
    void Initialize(string baseUrl);
    Task<bool> CheckHealthAsync();
    
    Task<SearchSubmitResponse?> SubmitImageAsync(
        Stream imageStream,
        string fileName,
        string matcher = "phash",
        int topK = 5,
        int? threshold = null);
    
    Task<SearchStatusResponse?> GetSearchStatusAsync(string jobId);
    
    Task<SearchResponse?> GetSearchResultAsync(string jobId);

    Task<RecentJobsResponse?> GetRecentJobsAsync(int? limit = null);
    
    Task<SearchInfoResponse?> GetSearchInfoAsync(string searchId);
    
    Task<ExifResponse?> GetExifDataAsync(string searchId, int rank);
    
    Task<byte[]?> GetVisualizationAsync(string searchId, int rank);
}
