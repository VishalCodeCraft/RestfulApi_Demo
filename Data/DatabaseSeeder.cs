using Microsoft.EntityFrameworkCore;
using RestfulApi.Models;

namespace RestfulApi.Data;

/// <summary>
/// Database seeder for initial data population.
/// REST Principle: Seed data provides a consistent starting point for development and testing.
/// 
/// Async Programming Principle: Database operations are async to properly handle I/O.
/// </summary>
public static class DatabaseSeeder
{
    /// <summary>
    /// Seeds the database with initial user data.
    /// Async Programming Principle: This method is async to properly await database operations.
    /// </summary>
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        // Async Programming Principle: Check if database already has data
        // Using async EF Core method instead of synchronous Count
        if (await context.Users.AnyAsync())
        {
            return; // Database already seeded
        }
        
        // REST Principle: Seed data represents sample resources for the API
        var users = new List<User>
        {
            new User
            {
                FirstName = "John",
                LastName = "Doe",
                Email = "john.doe@example.com",
                PhoneNumber = "+1-555-0101",
                DateOfBirth = new DateTime(1990, 5, 15),
                Address = "123 Main St",
                City = "New York",
                Country = "USA",
                PostalCode = "10001",
                SocialSecurityNumber = "123-45-6789",
                Salary = 75000,
                CreatedAt = DateTime.UtcNow.AddMonths(-6),
                IsActive = true,
                InternalNotes = "Key client contact"
            },
            new User
            {
                FirstName = "Jane",
                LastName = "Smith",
                Email = "jane.smith@example.com",
                PhoneNumber = "+1-555-0102",
                DateOfBirth = new DateTime(1985, 8, 22),
                Address = "456 Oak Ave",
                City = "Los Angeles",
                Country = "USA",
                PostalCode = "90001",
                SocialSecurityNumber = "987-65-4321",
                Salary = 85000,
                CreatedAt = DateTime.UtcNow.AddMonths(-3),
                IsActive = true,
                InternalNotes = "Team lead"
            },
            new User
            {
                FirstName = "Bob",
                LastName = "Johnson",
                Email = "bob.johnson@example.com",
                PhoneNumber = "+1-555-0103",
                DateOfBirth = new DateTime(1992, 3, 10),
                Address = "789 Pine Rd",
                City = "Chicago",
                Country = "USA",
                PostalCode = "60601",
                SocialSecurityNumber = "456-78-9012",
                Salary = 65000,
                CreatedAt = DateTime.UtcNow.AddMonths(-1),
                IsActive = false,
                InternalNotes = "On leave"
            },
            new User
            {
                FirstName = "Alice",
                LastName = "Williams",
                Email = "alice.williams@example.com",
                PhoneNumber = "+1-555-0104",
                DateOfBirth = new DateTime(1995, 7, 20),
                Address = "321 Elm St",
                City = "Boston",
                Country = "USA",
                PostalCode = "02101",
                SocialSecurityNumber = "111-22-3333",
                Salary = 70000,
                CreatedAt = DateTime.UtcNow.AddDays(-10),
                IsActive = true,
                InternalNotes = "New hire"
            },
            new User
            {
                FirstName = "Charlie",
                LastName = "Brown",
                Email = "charlie.brown@example.com",
                PhoneNumber = "+1-555-0105",
                DateOfBirth = new DateTime(1988, 12, 5),
                Address = "654 Maple Dr",
                City = "Seattle",
                Country = "USA",
                PostalCode = "98101",
                SocialSecurityNumber = "222-33-4444",
                Salary = 80000,
                CreatedAt = DateTime.UtcNow.AddMonths(-2),
                IsActive = true,
                InternalNotes = "Senior developer"
            }
        };
        
        // Async Programming Principle: Use AddRangeAsync for better performance with multiple entities
        await context.Users.AddRangeAsync(users);
        
        // Async Programming Principle: SaveChangesAsync is the proper async method for EF Core
        await context.SaveChangesAsync();
    }
}
