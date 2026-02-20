namespace ImageSearchClient.Models.Api;

public record SearchError
{
    public string Path { get; init; } = string.Empty;
    public string Error { get; init; } = string.Empty;
}
