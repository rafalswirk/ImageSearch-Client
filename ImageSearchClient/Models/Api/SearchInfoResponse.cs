namespace ImageSearchClient.Models.Api;

public record SearchInfoResponse
{
    public string SearchId { get; init; } = string.Empty;
    public string MatcherType { get; init; } = string.Empty;
    public int MaxRank { get; init; }
    public int TotalCompared { get; init; }
    public DateTime CreatedAt { get; init; }
}
