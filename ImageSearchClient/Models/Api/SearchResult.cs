namespace ImageSearchClient.Models.Api;

public record SearchResult
{
    public string Name { get; init; } = string.Empty;
    public string Path { get; init; } = string.Empty;
    public double Score { get; init; }
    public Dictionary<string, object>? Details { get; init; }
}
