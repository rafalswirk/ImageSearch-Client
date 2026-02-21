using ImageSearchClient.Models.Api;

namespace ImageSearchClient.Services;

public interface IPhotoSearchService
{
    string BaseUrl { get; set; }
    
    Task<bool> CheckHealthAsync();
    
    Task<SearchResponse?> SearchImageAsync(
        Stream imageStream,
        string fileName,
        string matcher = "phash",
        int topK = 5,
        int? threshold = null);
    
    Task<SearchInfoResponse?> GetSearchInfoAsync(string searchId);
    
    Task<ExifResponse?> GetExifDataAsync(string searchId, int rank);
    
    Task<byte[]?> GetVisualizationAsync(string searchId, int rank);
}
