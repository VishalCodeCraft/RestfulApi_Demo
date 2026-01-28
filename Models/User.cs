namespace RestfulApi.Models;

/// <summary>
/// Domain model representing a User entity.
/// REST Principle: This is the internal domain model. We don't expose this directly
/// to clients. Instead, we use DTOs (Data Transfer Objects) that match specific views.
/// This prevents over-fetching and allows us to control exactly what data clients receive.
/// </summary>
public class User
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
    
    // Internal/Admin fields - should not be exposed in public views
    public string SocialSecurityNumber { get; set; } = string.Empty;
    public decimal Salary { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsActive { get; set; }
    public string InternalNotes { get; set; } = string.Empty;
}
