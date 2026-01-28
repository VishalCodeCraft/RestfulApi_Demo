using RestfulApi.Models;
using RestfulApi.Models.DTOs;

namespace RestfulApi.Services;

/// <summary>
/// Service interface for user business logic.
/// REST Principle: Service layer separates HTTP concerns (handled by controllers)
/// from business logic. This makes the code testable and maintainable.
/// </summary>
public interface IUserService
{
    Task<PagedResponse<object>> GetUsersAsync(
        string view,
        int pageNumber,
        int pageSize,
        string? sortBy,
        string? sortOrder,
        string? filter);
    
    Task<object?> GetUserByIdAsync(int id, string view);
    Task<User> CreateUserAsync(CreateUserDto createDto);
    Task<User?> UpdateUserAsync(int id, UpdateUserDto updateDto);
    Task<bool> DeleteUserAsync(int id);
}
