using Microsoft.EntityFrameworkCore;
using RestfulApi.Models;

namespace RestfulApi.Data;

/// <summary>
/// Entity Framework Core DbContext for the application.
/// REST Principle: DbContext abstracts database operations, allowing the service layer
/// to work with entities without knowing database implementation details.
/// 
/// Async Programming Principle: Entity Framework Core provides async methods
/// (ToListAsync, FindAsync, SaveChangesAsync) that properly release threads during I/O.
/// </summary>
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
    
    /// <summary>
    /// Users table in the database.
    /// REST Principle: This represents the User resource in the database.
    /// </summary>
    public DbSet<User> Users { get; set; }
    
    /// <summary>
    /// Configures entity relationships and constraints.
    /// REST Principle: Database constraints ensure data integrity at the persistence layer.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // REST Principle: Configure User entity with proper constraints
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.Address).HasMaxLength(500);
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.Country).HasMaxLength(100);
            entity.Property(e => e.PostalCode).HasMaxLength(20);
            entity.Property(e => e.SocialSecurityNumber).HasMaxLength(20);
            entity.Property(e => e.Salary).HasColumnType("decimal(18,2)");
            entity.Property(e => e.InternalNotes).HasMaxLength(1000);
            
            // REST Principle: Index on Email for faster lookups
            entity.HasIndex(e => e.Email).IsUnique();
        });
    }
}
