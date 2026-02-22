using System.Net.Http.Headers;
using System.Text.Json;
using ImageSearchClient.Models.Api;

namespace ImageSearchClient.Services;

public class PhotoSearchServiceHttpClient : IPhotoSearchService
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;

    public string BaseUrl { get; set; } = Consts.DefaultServerUrl;

    public PhotoSearchServiceHttpClient()
    {
        _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromMinutes(10),
        };
        _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("curl/7.54.1");
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.SnakeCaseLower,
            PropertyNameCaseInsensitive = true
        };
    }

    public async Task<bool> CheckHealthAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync($"{BaseUrl}/health");
            return response.IsSuccessStatusCode;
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
            using var content = new MultipartFormDataContent();

            var streamContent = new StreamContent(imageStream);
            streamContent.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
            content.Add(streamContent, "query", fileName);
            content.Add(new StringContent(matcher), "matcher");
            content.Add(new StringContent(topK.ToString()), "top_k");

            if (threshold.HasValue)
            {
                content.Add(new StringContent(threshold.Value.ToString()), "threshold");
            }

            var submitResponse = await _httpClient.PostAsync($"{BaseUrl}/search/submit", content);
            submitResponse.EnsureSuccessStatusCode();

            var submitJson = await submitResponse.Content.ReadAsStringAsync();
            var submitData = JsonSerializer.Deserialize<SearchSubmitResponse>(submitJson, _jsonOptions);

            if (submitData == null || string.IsNullOrWhiteSpace(submitData.JobId))
            {
                throw new Exception("Search submission failed: missing job id.");
            }

            while (true)
            {
                var statusResponse = await _httpClient.GetAsync($"{BaseUrl}/search/status/{submitData.JobId}");
                statusResponse.EnsureSuccessStatusCode();

                var statusJson = await statusResponse.Content.ReadAsStringAsync();
                var statusData = JsonSerializer.Deserialize<SearchStatusResponse>(statusJson, _jsonOptions);

                if (statusData == null)
                {
                    throw new Exception("Search status check failed: empty response.");
                }

                if (string.Equals(statusData.Status, "completed", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }

                if (string.Equals(statusData.Status, "failed", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(statusData.Status, "error", StringComparison.OrdinalIgnoreCase))
                {
                    throw new Exception($"Search failed with status: {statusData.Status}.");
                }

                await Task.Delay(TimeSpan.FromSeconds(2));
            }

            var resultResponse = await _httpClient.GetAsync($"{BaseUrl}/search/result/{submitData.JobId}");
            resultResponse.EnsureSuccessStatusCode();

            var resultJson = await resultResponse.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<SearchResponse>(resultJson, _jsonOptions);
        }
        catch (HttpRequestException ex)
        {
            throw new Exception($"Search failed: {ex.Message}", ex);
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
            var response = await _httpClient.GetAsync($"{BaseUrl}/search/{searchId}/info");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<SearchInfoResponse>(json, _jsonOptions);
        }
        catch (HttpRequestException ex)
        {
            throw new Exception($"Failed to get search info: {ex.Message}", ex);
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
            var response = await _httpClient.GetAsync($"{BaseUrl}/search/{searchId}/exif/{rank}");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<ExifResponse>(json, _jsonOptions);
        }
        catch (HttpRequestException ex)
        {
            throw new Exception($"Failed to get EXIF data: {ex.Message}", ex);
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
            var response = await _httpClient.GetAsync($"{BaseUrl}/visualize/{searchId}/{rank}");
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadAsByteArrayAsync();
        }
        catch (HttpRequestException ex)
        {
            throw new Exception($"Failed to get visualization: {ex.Message}", ex);
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to get visualization: {ex.Message}", ex);
        }
    }
}
