namespace RestfulApi.Models.DTOs;

/// <summary>
/// Public view DTO - safe information for public-facing endpoints.
/// REST Principle: This view ensures sensitive information is never exposed publicly.
/// Used for public profiles or when data might be cached or shared publicly.
/// </summary>
public class UserPublicDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
}
