namespace RestfulApi.Models.DTOs;

/// <summary>
/// DTO for updating a user (PATCH - partial update).
/// REST Principle: All properties are nullable to support partial updates.
/// This allows clients to send only the fields they want to change,
/// following the PATCH verb semantics correctly.
/// </summary>
public class UpdateUserDto
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }
    public string? PostalCode { get; set; }
    public string? SocialSecurityNumber { get; set; }
    public decimal? Salary { get; set; }
    public bool? IsActive { get; set; }
    public string? InternalNotes { get; set; }
}
