namespace ImageSearchClient.Models.Api;

public record SearchResponse
{
    public string SearchId { get; init; } = string.Empty;
    public string InputImage { get; init; } = string.Empty;
    public string MatcherType { get; init; } = string.Empty;
    public int TotalCompared { get; init; }
    public int MaxResults { get; init; }
    public double SuccessRate { get; init; }
    public List<SearchResult> Results { get; init; } = new();
    public List<SearchError> Errors { get; init; } = new();
    public Dictionary<string, object>? Metadata { get; init; }
}
