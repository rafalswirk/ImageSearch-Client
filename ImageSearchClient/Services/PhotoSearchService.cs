using Flurl;
using Flurl.Http;
using Flurl.Http.Configuration;
using ImageSearchClient.Models.Api;

namespace ImageSearchClient.Services;

public class PhotoSearchService
{
    public string BaseUrl { get; set; } = Consts.DefaultServerUrl;

    public PhotoSearchService()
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

    public async Task<SearchResponse?> SearchImageAsync(
        Stream imageStream,
        string fileName,
        string matcher = "phash",
        int topK = 5,
        int? threshold = null)
    {
        try
        {
            var request = BaseUrl
                .AppendPathSegment("search")
                .PostMultipartAsync(mp =>
                {
                    mp.AddFile("query", imageStream, fileName, "image/jpeg");
                    mp.AddString("matcher", matcher);
                    mp.AddString("top_k", topK.ToString());

                    if (threshold.HasValue)
                    {
                        mp.AddString("threshold", threshold.Value.ToString());
                    }
                });

            return await request.ReceiveJson<SearchResponse>();
        }
        catch (FlurlHttpException ex)
        {
            var errorDetails = await ex.GetResponseStringAsync();
            throw new Exception($"Search failed: {ex.Message}. Details: {errorDetails}", ex);
        }
        catch (Exception ex)
        {
            throw new Exception($"Search failed: {ex.Message}", ex);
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
        catch (Exception ex)
        {
            throw new Exception($"Failed to get recent jobs: {ex.Message}", ex);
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
            var errorDetails = await ex.GetResponseStringAsync();
            throw new Exception($"Failed to get visualization: {ex.Message}. Details: {errorDetails}", ex);
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to get visualization: {ex.Message}", ex);
        }
    }
}
