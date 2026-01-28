namespace RestfulApi.Models.DTOs;

/// <summary>
/// Summary view DTO - minimal information for list views.
/// REST Principle: This view prevents over-fetching by only including essential fields.
/// Used when clients need a quick overview, such as in dropdown lists or search results.
/// </summary>
public class UserSummaryDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
