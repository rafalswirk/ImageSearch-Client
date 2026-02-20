namespace ImageSearchClient.Models.Api;

public record ExifResponse
{
    public string Filename { get; init; } = string.Empty;
    public string Camera { get; init; } = string.Empty;
    public string TakenAt { get; init; } = string.Empty;
}
