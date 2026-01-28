namespace RestfulApi.Models.DTOs;

/// <summary>
/// Detailed view DTO - comprehensive information for detailed views.
/// REST Principle: This view provides all public information without sensitive data.
/// Used when clients need complete user information for detailed pages or forms.
/// </summary>
public class UserDetailedDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public bool IsActive { get; set; }
}
