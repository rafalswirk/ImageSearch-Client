using Flurl;
using Flurl.Http;
using Flurl.Http.Configuration;
using ImageSearchClient.Models.Api;

namespace ImageSearchClient.Services;

public class PhotoSearchServiceFlurl : IPhotoSearchService
{
    private string _baseUrl = string.Empty;
    public string BaseUrl => _baseUrl;
    //public string BaseUrl { get; } = Consts.DefaultServerUrl;

    public PhotoSearchServiceFlurl()
    {
        // Configure Flurl globally with snake_case JSON serialization
        FlurlHttp.Clients.WithDefaults(builder =>
        {
            builder.Settings.Timeout = TimeSpan.FromMinutes(10);
            builder.Settings.JsonSerializer = new DefaultJsonSerializer(new System.Text.Json.JsonSerializerOptions
            {
                PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.SnakeCaseLower,
                PropertyNameCaseInsensitive = true
            });
        });
    }

    public async Task<bool> CheckHealthAsync()
    {
        try
        {
            var response = await BaseUrl
                .AppendPathSegment("health")
                .GetAsync();

            return response.StatusCode == 200;
        }
        catch
        {
            return false;
        }
    }

    public async Task<SearchSubmitResponse?> SubmitImageAsync(
        Stream imageStream,
        string fileName,
        string matcher = "phash",
        int topK = 5,
        int? threshold = null)
    {
        try
        {
            return await BaseUrl
                .AppendPathSegment("search/submit")
                .PostMultipartAsync(mp =>
                {
                    mp.AddFile("query", imageStream, fileName, "image/jpeg");
                    mp.AddString("matcher", matcher);
                    mp.AddString("top_k", topK.ToString());

                    if (threshold.HasValue)
                    {
                        mp.AddString("threshold", threshold.Value.ToString());
                    }
                })
                .ReceiveJson<SearchSubmitResponse>();
        }
        catch (FlurlHttpException ex)
        {
            var errorDetails = await ex.GetResponseStringAsync();
            throw new Exception($"Search submission failed: {ex.Message}. Details: {errorDetails}", ex);
        }
    }

    public async Task<SearchStatusResponse?> GetSearchStatusAsync(string jobId)
    {
        try
        {
            return await BaseUrl
                .AppendPathSegment($"search/status/{jobId}")
                .GetJsonAsync<SearchStatusResponse>();
        }
        catch (FlurlHttpException ex)
        {
            var errorDetails = await ex.GetResponseStringAsync();
            throw new Exception($"Failed to get search status: {ex.Message}. Details: {errorDetails}", ex);
        }
    }

    public async Task<SearchResponse?> GetSearchResultAsync(string jobId)
    {
        try
        {
            return await BaseUrl
                .AppendPathSegment($"search/result/{jobId}")
                .GetJsonAsync<SearchResponse>();
        }
        catch (FlurlHttpException ex)
        {
            var errorDetails = await ex.GetResponseStringAsync();
            throw new Exception($"Failed to get search result: {ex.Message}. Details: {errorDetails}", ex);
        }
    }

    public async Task<RecentJobsResponse?> GetRecentJobsAsync(int? limit = null)
    {
        try
        {
            var request = BaseUrl
                .AppendPathSegment("search/jobs/recent");

            if (limit.HasValue)
            {
                request = request.SetQueryParam("limit", limit.Value);
            }

            return await request.GetJsonAsync<RecentJobsResponse>();
        }
        catch (FlurlHttpException ex)
        {
            var errorDetails = await ex.GetResponseStringAsync();
            throw new Exception($"Failed to get recent jobs: {ex.Message}. Details: {errorDetails}", ex);
        }
    }

    public async Task<SearchInfoResponse?> GetSearchInfoAsync(string searchId)
    {
        try
        {
            return await BaseUrl
                .AppendPathSegment($"search/{searchId}/info")
                .GetJsonAsync<SearchInfoResponse>();
        }
        catch (FlurlHttpException ex)
        {
            var errorDetails = await ex.GetResponseStringAsync();
            throw new Exception($"Failed to get search info: {ex.Message}. Details: {errorDetails}", ex);
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to get search info: {ex.Message}", ex);
        }
    }

    public async Task<ExifResponse?> GetExifDataAsync(string searchId, int rank)
    {
        try
        {
            return await BaseUrl
                .AppendPathSegment($"search/{searchId}/exif/{rank}")
                .GetJsonAsync<ExifResponse>();
        }
        catch (FlurlHttpException ex)
        {
            var errorDetails = await ex.GetResponseStringAsync();
            throw new Exception($"Failed to get EXIF data: {ex.Message}. Details: {errorDetails}", ex);
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to get EXIF data: {ex.Message}", ex);
        }
    }

    public async Task<byte[]?> GetVisualizationAsync(string searchId, int rank)
    {
        try
        {
            return await BaseUrl
                .AppendPathSegment($"visualize/{searchId}/{rank}")
                .GetBytesAsync();
        }
        catch (FlurlHttpException ex)
        {
            await Application.Current!.MainPage!.DisplayAlert("Error", ex.Message, "Ok");
            var errorDetails = await ex.GetResponseStringAsync();
            throw new Exception($"Failed to get visualization: {ex.Message}. Details: {errorDetails}", ex);
        }
        catch (Exception ex)
        {
            await Application.Current!.MainPage!.DisplayAlert("Error", ex.Message, "Ok");
            throw new Exception($"Failed to get visualization: {ex.Message}", ex);
        }
    }

    public void Initialize(string baseUrl)
    {
        _baseUrl = baseUrl;
    }
}
