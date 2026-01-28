namespace RestfulApi.Models.DTOs;

/// <summary>
/// Standardized error response format.
/// REST Principle: Consistent error response format across all endpoints
/// makes it easier for clients to handle errors predictably. This follows
/// the RFC 7807 Problem Details for HTTP APIs standard.
/// </summary>
public class ErrorResponse
{
    public string Type { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int Status { get; set; }
    public string Detail { get; set; } = string.Empty;
    public string? Instance { get; set; }
    public Dictionary<string, string[]>? Errors { get; set; }
}
