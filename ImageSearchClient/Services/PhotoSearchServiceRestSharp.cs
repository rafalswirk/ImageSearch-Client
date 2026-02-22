using System.Text.Json;
using ImageSearchClient.Models.Api;
using RestSharp;
using RestSharp.Serializers.Json;

namespace ImageSearchClient.Services;

public class PhotoSearchServiceRestSharp : IPhotoSearchService
{
    private readonly RestClient _client;
    private readonly JsonSerializerOptions _jsonOptions;

    public string BaseUrl { get; set; } = Consts.DefaultServerUrl;

    public PhotoSearchServiceRestSharp()
    {
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
            PropertyNameCaseInsensitive = true
        };

        var options = new RestClientOptions(BaseUrl)
        {
            Timeout = TimeSpan.FromMinutes(10)
        };

        _client = new RestClient(options, configureSerialization: s => 
            s.UseSystemTextJson(_jsonOptions));
    }

    public async Task<bool> CheckHealthAsync()
    {
        try
        {
            var request = new RestRequest("health");
            var response = await _client.ExecuteAsync(request);
            return response.IsSuccessful;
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
            var submitRequest = new RestRequest("search/submit", Method.Post);

            submitRequest.AddFile("query", () => imageStream, fileName, "image/jpeg");
            submitRequest.AddParameter("matcher", matcher);
            submitRequest.AddParameter("top_k", topK.ToString());

            if (threshold.HasValue)
            {
                submitRequest.AddParameter("threshold", threshold.Value.ToString());
            }

            var submitResponse = await _client.ExecuteAsync<SearchSubmitResponse>(submitRequest);

            if (!submitResponse.IsSuccessful)
            {
                throw new Exception($"Search failed: {submitResponse.ErrorMessage ?? submitResponse.StatusDescription}");
            }

            if (submitResponse.Data == null || string.IsNullOrWhiteSpace(submitResponse.Data.JobId))
            {
                throw new Exception("Search submission failed: missing job id.");
            }

            while (true)
            {
                var statusRequest = new RestRequest($"search/status/{submitResponse.Data.JobId}");
                var statusResponse = await _client.ExecuteAsync<SearchStatusResponse>(statusRequest);

                if (!statusResponse.IsSuccessful)
                {
                    throw new Exception($"Search status failed: {statusResponse.ErrorMessage ?? statusResponse.StatusDescription}");
                }

                if (statusResponse.Data == null)
                {
                    throw new Exception("Search status check failed: empty response.");
                }

                if (string.Equals(statusResponse.Data.Status, "completed", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }

                if (string.Equals(statusResponse.Data.Status, "failed", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(statusResponse.Data.Status, "error", StringComparison.OrdinalIgnoreCase))
                {
                    throw new Exception($"Search failed with status: {statusResponse.Data.Status}.");
                }

                await Task.Delay(TimeSpan.FromSeconds(2));
            }

            var resultRequest = new RestRequest($"search/result/{submitResponse.Data.JobId}");
            var resultResponse = await _client.ExecuteAsync<SearchResponse>(resultRequest);

            if (!resultResponse.IsSuccessful)
            {
                throw new Exception($"Search result failed: {resultResponse.ErrorMessage ?? resultResponse.StatusDescription}");
            }

            return resultResponse.Data;
        }
        catch (Exception ex)
        {
            throw new Exception($"Search failed: {ex.Message}", ex);
        }
    }

    public async Task<SearchInfoResponse?> GetSearchInfoAsync(string searchId)
    {
        try
        {
            var request = new RestRequest($"search/{searchId}/info");
            var response = await _client.ExecuteAsync<SearchInfoResponse>(request);

            if (!response.IsSuccessful)
            {
                throw new Exception($"Failed to get search info: {response.ErrorMessage ?? response.StatusDescription}");
            }

            return response.Data;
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
            var request = new RestRequest($"search/{searchId}/exif/{rank}");
            var response = await _client.ExecuteAsync<ExifResponse>(request);

            if (!response.IsSuccessful)
            {
                throw new Exception($"Failed to get EXIF data: {response.ErrorMessage ?? response.StatusDescription}");
            }

            return response.Data;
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
            var request = new RestRequest($"visualize/{searchId}/{rank}");
            var response = await _client.ExecuteAsync(request);

            if (!response.IsSuccessful)
            {
                throw new Exception($"Failed to get visualization: {response.ErrorMessage ?? response.StatusDescription}");
            }

            return response.RawBytes;
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to get visualization: {ex.Message}", ex);
        }
    }
}
