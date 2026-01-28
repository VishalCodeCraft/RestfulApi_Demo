using Microsoft.EntityFrameworkCore;
using RestfulApi.Data;
using RestfulApi.Models;
using RestfulApi.Models.DTOs;

namespace RestfulApi.Services;

/// <summary>
/// Service implementation for user operations using Entity Framework Core.
/// REST Principle: This service handles business logic and data transformation.
/// Controllers delegate to services, keeping HTTP protocol concerns separate
/// from business logic. This separation is crucial for scalable REST APIs.
/// 
/// Async Programming Principle: All database operations use EF Core async methods
/// (ToListAsync, FindAsync, SaveChangesAsync) which properly release threads during I/O.
/// </summary>
public class UserService : IUserService
{
    private readonly ApplicationDbContext _context;
    private readonly IViewConfigurationService _viewService;
    
    public UserService(ApplicationDbContext context, IViewConfigurationService viewService)
    {
        _context = context;
        _viewService = viewService;
    }
    
    /// <summary>
    /// Gets paginated, filtered, and sorted users with the specified view.
    /// REST Principle: This method demonstrates how to handle query parameters
    /// (pagination, sorting, filtering) in a RESTful way. These are common
    /// patterns for collection endpoints.
    /// 
    /// Async Programming Principle: Uses EF Core async methods (ToListAsync) which
    /// release threads back to the thread pool while waiting for database I/O.
    /// </summary>
    public async Task<PagedResponse<object>> GetUsersAsync(
        string view,
        int pageNumber,
        int pageSize,
        string? sortBy,
        string? sortOrder,
        string? filter)
    {
        // REST Principle: Start with IQueryable to build query efficiently
        // Async Programming Principle: IQueryable defers execution until ToListAsync is called
        IQueryable<User> query = _context.Users;
        
        // REST Principle: Apply filtering first (reduces dataset before sorting/pagination)
        // Async Programming Principle: Filtering happens at database level, not in memory
        if (!string.IsNullOrWhiteSpace(filter))
        {
            var filterLower = filter.ToLowerInvariant();
            query = query.Where(u =>
                u.FirstName.ToLower().Contains(filterLower) ||
                u.LastName.ToLower().Contains(filterLower) ||
                u.Email.ToLower().Contains(filterLower) ||
                u.City.ToLower().Contains(filterLower));
        }
        
        // REST Principle: Apply sorting before pagination to ensure consistent results
        // Async Programming Principle: Sorting happens at database level
        query = ApplySorting(query, sortBy, sortOrder);
        
        // REST Principle: Calculate total count before pagination
        // Async Programming Principle: CountAsync is async and releases thread during I/O
        var totalCount = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        
        // REST Principle: Apply pagination (take only the requested page)
        // Async Programming Principle: Skip and Take are applied to IQueryable, executed at database
        var pagedUsers = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(); // This is where the actual async database query executes
        
        // REST Principle: Transform to appropriate DTO based on view
        // This is done in memory after database query (small dataset due to pagination)
        var dtoUsers = pagedUsers.Select(u => MapToView(u, view)).ToList();
        
        var response = new PagedResponse<object>
        {
            Data = dtoUsers,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        };
        
        return response;
    }
    
    /// <summary>
    /// Gets a single user by ID with the specified view.
    /// REST Principle: Single resource endpoints should also support views
    /// to maintain consistency across the API.
    /// 
    /// Async Programming Principle: FindAsync is the proper async method for EF Core lookups.
    /// </summary>
    public async Task<object?> GetUserByIdAsync(int id, string view)
    {
        // Async Programming Principle: FindAsync releases thread while waiting for database
        var user = await _context.Users.FindAsync(id);
        
        if (user == null)
            return null;
        
        return MapToView(user, view);
    }
    
    /// <summary>
    /// Creates a new user.
    /// REST Principle: POST operations create new resources. The service
    /// handles business logic like timestamp setting.
    /// 
    /// Async Programming Principle: AddAsync and SaveChangesAsync are proper async EF Core methods.
    /// </summary>
    public async Task<User> CreateUserAsync(CreateUserDto createDto)
    {
        var user = new User
        {
            FirstName = createDto.FirstName,
            LastName = createDto.LastName,
            Email = createDto.Email,
            PhoneNumber = createDto.PhoneNumber,
            DateOfBirth = createDto.DateOfBirth,
            Address = createDto.Address,
            City = createDto.City,
            Country = createDto.Country,
            PostalCode = createDto.PostalCode,
            SocialSecurityNumber = createDto.SocialSecurityNumber,
            Salary = createDto.Salary,
            InternalNotes = createDto.InternalNotes,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };
        
        // Async Programming Principle: AddAsync is async (though for single entity, Add is fine too)
        // SaveChangesAsync is crucial - it's the async method that releases thread during I/O
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
        
        return user;
    }
    
    /// <summary>
    /// Updates an existing user (supports partial updates for PATCH).
    /// REST Principle: PATCH allows partial updates, so we only update
    /// fields that are provided (non-null). PUT would require all fields.
    /// 
    /// Async Programming Principle: FindAsync and SaveChangesAsync are proper async methods.
    /// </summary>
    public async Task<User?> UpdateUserAsync(int id, UpdateUserDto updateDto)
    {
        // Async Programming Principle: FindAsync releases thread during database lookup
        var user = await _context.Users.FindAsync(id);
        
        if (user == null)
            return null;
        
        // REST Principle: PATCH semantics - only update provided fields
        if (updateDto.FirstName != null) user.FirstName = updateDto.FirstName;
        if (updateDto.LastName != null) user.LastName = updateDto.LastName;
        if (updateDto.Email != null) user.Email = updateDto.Email;
        if (updateDto.PhoneNumber != null) user.PhoneNumber = updateDto.PhoneNumber;
        if (updateDto.DateOfBirth.HasValue) user.DateOfBirth = updateDto.DateOfBirth.Value;
        if (updateDto.Address != null) user.Address = updateDto.Address;
        if (updateDto.City != null) user.City = updateDto.City;
        if (updateDto.Country != null) user.Country = updateDto.Country;
        if (updateDto.PostalCode != null) user.PostalCode = updateDto.PostalCode;
        if (updateDto.SocialSecurityNumber != null) user.SocialSecurityNumber = updateDto.SocialSecurityNumber;
        if (updateDto.Salary.HasValue) user.Salary = updateDto.Salary.Value;
        if (updateDto.IsActive.HasValue) user.IsActive = updateDto.IsActive.Value;
        if (updateDto.InternalNotes != null) user.InternalNotes = updateDto.InternalNotes;
        
        user.UpdatedAt = DateTime.UtcNow;
        
        // Async Programming Principle: SaveChangesAsync releases thread during database write
        await _context.SaveChangesAsync();
        
        return user;
    }
    
    /// <summary>
    /// Deletes a user by ID.
    /// REST Principle: DELETE operations should be idempotent - deleting
    /// a non-existent resource should not cause an error (returns false).
    /// 
    /// Async Programming Principle: FindAsync and SaveChangesAsync are proper async methods.
    /// </summary>
    public async Task<bool> DeleteUserAsync(int id)
    {
        // Async Programming Principle: FindAsync releases thread during database lookup
        var user = await _context.Users.FindAsync(id);
        
        if (user == null)
            return false;
        
        // Async Programming Principle: Remove is synchronous (just marks for deletion)
        // SaveChangesAsync is the async operation that releases thread during I/O
        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
        
        return true;
    }
    
    /// <summary>
    /// Maps a User entity to the appropriate DTO based on view.
    /// REST Principle: View-based mapping prevents over-fetching and ensures
    /// clients only receive data appropriate for their use case and permissions.
    /// </summary>
    private object MapToView(User user, string view)
    {
        return view.ToLowerInvariant() switch
        {
            ViewConfigurationService.ViewSummary => new UserSummaryDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email
            },
            ViewConfigurationService.ViewDetailed => new UserDetailedDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                DateOfBirth = user.DateOfBirth,
                Address = user.Address,
                City = user.City,
                Country = user.Country,
                PostalCode = user.PostalCode,
                CreatedAt = user.CreatedAt,
                IsActive = user.IsActive
            },
            ViewConfigurationService.ViewPublic => new UserPublicDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                City = user.City,
                Country = user.Country
            },
            ViewConfigurationService.ViewInternal => new UserInternalDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                DateOfBirth = user.DateOfBirth,
                Address = user.Address,
                City = user.City,
                Country = user.Country,
                PostalCode = user.PostalCode,
                SocialSecurityNumber = user.SocialSecurityNumber,
                Salary = user.Salary,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt,
                IsActive = user.IsActive,
                InternalNotes = user.InternalNotes
            },
            _ => throw new ArgumentException($"Unknown view: {view}", nameof(view))
        };
    }
    
    /// <summary>
    /// Applies sorting to the IQueryable.
    /// REST Principle: Sorting is specified via query parameters.
    /// 
    /// Async Programming Principle: Sorting is applied to IQueryable, executed at database level.
    /// </summary>
    private IQueryable<User> ApplySorting(IQueryable<User> query, string? sortBy, string? sortOrder)
    {
        if (string.IsNullOrWhiteSpace(sortBy))
            return query;
        
        var isDescending = sortOrder?.ToLowerInvariant() == "desc";
        
        // REST Principle: Property-based sorting. In production, you'd validate
        // that sortBy matches an actual property to prevent errors.
        return sortBy.ToLowerInvariant() switch
        {
            "firstname" => isDescending ? query.OrderByDescending(u => u.FirstName) : query.OrderBy(u => u.FirstName),
            "lastname" => isDescending ? query.OrderByDescending(u => u.LastName) : query.OrderBy(u => u.LastName),
            "email" => isDescending ? query.OrderByDescending(u => u.Email) : query.OrderBy(u => u.Email),
            "city" => isDescending ? query.OrderByDescending(u => u.City) : query.OrderBy(u => u.City),
            "createdat" => isDescending ? query.OrderByDescending(u => u.CreatedAt) : query.OrderBy(u => u.CreatedAt),
            _ => isDescending ? query.OrderByDescending(u => u.Id) : query.OrderBy(u => u.Id) // Default sort
        };
    }
}
