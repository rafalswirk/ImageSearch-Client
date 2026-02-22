namespace ImageSearchClient.Models.Api;

public record SearchStatusResponse
{
    public string JobId { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public string CreatedAt { get; init; } = string.Empty;
    public string? SearchId { get; init; }
    public string? CompletedAt { get; init; }
    public string? Error { get; init; }
}
