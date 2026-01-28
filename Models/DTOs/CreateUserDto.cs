namespace RestfulApi.Models.DTOs;

/// <summary>
/// DTO for creating a new user.
/// REST Principle: POST requests use a separate DTO that only includes fields
/// that can be set during creation. This prevents clients from setting
/// system-managed fields like Id, CreatedAt, etc.
/// </summary>
public class CreateUserDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string SocialSecurityNumber { get; set; } = string.Empty;
    public decimal Salary { get; set; }
    public string InternalNotes { get; set; } = string.Empty;
}
