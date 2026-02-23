namespace ImageSearchClient.Models.Api;

public record RecentJobsResponse
{
    public List<SearchStatusResponse> Jobs { get; init; } = new();
    public int Total { get; init; }
}
