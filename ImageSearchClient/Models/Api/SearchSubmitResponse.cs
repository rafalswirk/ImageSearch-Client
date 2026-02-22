namespace ImageSearchClient.Models.Api;

public record SearchSubmitResponse
{
    public string JobId { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
}
