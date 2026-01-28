using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using RestfulApi.Configuration;
using RestfulApi.Models.DTOs;
using RestfulApi.Services;

namespace RestfulApi.Controllers;

/// <summary>
/// RESTful controller for User resources.
/// REST Principle: Controllers handle HTTP protocol concerns (status codes, request/response formatting).
/// Business logic is delegated to services, maintaining separation of concerns.
/// 
/// RESTful Design Decisions:
/// - Resource-based URL: /api/users (not /api/getUsers or /api/userActions)
/// - HTTP verbs indicate actions: GET (read), POST (create), PUT (replace), PATCH (partial update), DELETE (remove)
/// - Proper status codes: 200 (OK), 201 (Created), 400 (Bad Request), 404 (Not Found), 422 (Unprocessable Entity), 500 (Server Error)
/// - View parameter allows clients to request different data shapes without creating separate endpoints
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly IViewConfigurationService _viewService;
    private readonly ApiSettings _apiSettings;
    
    public UsersController(
        IUserService userService,
        IViewConfigurationService viewService,
        IOptions<ApiSettings> apiSettings)
    {
        _userService = userService;
        _viewService = viewService;
        _apiSettings = apiSettings.Value; // REST Principle: Options pattern provides strongly-typed configuration
    }
    
    /// <summary>
    /// GET /api/users - Retrieve a collection of users with pagination, filtering, sorting, and views.
    /// REST Principle: Collection endpoints support query parameters for pagination, filtering, and sorting.
    /// The view parameter controls which fields are returned, preventing over-fetching.
    /// 
    /// Async Programming Principle: This controller method is async, allowing the thread to be released
    /// back to the thread pool while waiting for the service to complete. This improves scalability
    /// by allowing the server to handle more concurrent requests.
    /// </summary>
    /// <param name="view">Predefined view name (summary, detailed, public, internal). Defaults to 'summary'.</param>
    /// <param name="pageNumber">Page number (default: 1). REST Principle: Pagination prevents returning huge datasets.</param>
    /// <param name="pageSize">Items per page (default: 10, max: 100). REST Principle: Limits prevent resource exhaustion.</param>
    /// <param name="sortBy">Field to sort by (firstName, lastName, email, city, createdAt).</param>
    /// <param name="sortOrder">Sort direction (asc or desc). Default: asc.</param>
    /// <param name="filter">Search filter (searches firstName, lastName, email, city).</param>
    /// <returns>Paged response with users in the requested view format.</returns>
    /// <response code="200">Successfully retrieved users.</response>
    /// <response code="400">Invalid view parameter or query parameters.</response>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResponse<object>>> GetUsers(
        [FromQuery] string? view,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? sortBy = null,
        [FromQuery] string? sortOrder = "asc",
        [FromQuery] string? filter = null)
    {
        // REST Principle: Validate view parameter before processing request.
        // Invalid views return 400 Bad Request, not 404, because the endpoint exists but the request is malformed.
        var viewToUse = string.IsNullOrWhiteSpace(view) 
            ? _viewService.GetDefaultView() 
            : view;
        
        if (!_viewService.IsValidView(viewToUse))
        {
            return BadRequest(new ErrorResponse
            {
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                Title = "Invalid View Parameter",
                Status = StatusCodes.Status400BadRequest,
                Detail = $"The view '{view}' is not valid. Available views: {string.Join(", ", _viewService.GetAvailableViews())}",
                Instance = HttpContext.Request.Path
            });
        }
        
        // REST Principle: Validate pagination parameters to prevent abuse.
        // Using strongly-typed configuration instead of IConfiguration
        if (pageSize > _apiSettings.MaxPageSize)
        {
            return BadRequest(new ErrorResponse
            {
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                Title = "Invalid Page Size",
                Status = StatusCodes.Status400BadRequest,
                Detail = $"Page size cannot exceed {_apiSettings.MaxPageSize}.",
                Instance = HttpContext.Request.Path
            });
        }
        
        if (pageNumber < 1 || pageSize < 1)
        {
            return BadRequest(new ErrorResponse
            {
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                Title = "Invalid Pagination Parameters",
                Status = StatusCodes.Status400BadRequest,
                Detail = "Page number and page size must be greater than 0.",
                Instance = HttpContext.Request.Path
            });
        }
        
        // REST Principle: Delegate to service layer for business logic.
        // Async Programming Principle: await releases the thread back to the thread pool
        // while waiting for the service operation to complete. This is crucial for scalability.
        var result = await _userService.GetUsersAsync(
            viewToUse,
            pageNumber,
            pageSize,
            sortBy,
            sortOrder,
            filter);
        
        // REST Principle: 200 OK is appropriate for successful GET requests.
        return Ok(result);
    }
    
    /// <summary>
    /// GET /api/users/{id} - Retrieve a single user by ID with view support.
    /// REST Principle: Resource identifiers in URLs (not query parameters) for single resources.
    /// The view parameter still applies to maintain consistency.
    /// 
    /// Async Programming Principle: Async/await pattern allows non-blocking I/O operations,
    /// improving server throughput and responsiveness.
    /// </summary>
    /// <param name="id">User identifier.</param>
    /// <param name="view">Predefined view name. Defaults to 'summary'.</param>
    /// <returns>User in the requested view format.</returns>
    /// <response code="200">User found and returned.</response>
    /// <response code="400">Invalid view parameter.</response>
    /// <response code="404">User not found.</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<object>> GetUser(int id, [FromQuery] string? view)
    {
        // REST Principle: Validate view parameter.
        var viewToUse = string.IsNullOrWhiteSpace(view) 
            ? _viewService.GetDefaultView() 
            : view;
        
        if (!_viewService.IsValidView(viewToUse))
        {
            return BadRequest(new ErrorResponse
            {
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                Title = "Invalid View Parameter",
                Status = StatusCodes.Status400BadRequest,
                Detail = $"The view '{view}' is not valid. Available views: {string.Join(", ", _viewService.GetAvailableViews())}",
                Instance = HttpContext.Request.Path
            });
        }
        
        var user = await _userService.GetUserByIdAsync(id, viewToUse);
        
        // REST Principle: 404 Not Found when resource doesn't exist.
        if (user == null)
        {
            return NotFound(new ErrorResponse
            {
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.4",
                Title = "User Not Found",
                Status = StatusCodes.Status404NotFound,
                Detail = $"User with ID {id} was not found.",
                Instance = HttpContext.Request.Path
            });
        }
        
        // REST Principle: 200 OK for successful GET of existing resource.
        return Ok(user);
    }
    
    /// <summary>
    /// POST /api/users - Create a new user.
    /// REST Principle: POST creates new resources. The request body contains the resource data.
    /// Returns 201 Created with Location header pointing to the new resource.
    /// 
    /// Async Programming Principle: Database insert operations are I/O-bound and should always
    /// be async. The await keyword ensures the thread is released while waiting for the database.
    /// </summary>
    /// <param name="createDto">User data for creation.</param>
    /// <returns>Created user.</returns>
    /// <response code="201">User successfully created.</response>
    /// <response code="400">Invalid request data.</response>
    /// <response code="422">Validation errors in request data.</response>
    [HttpPost]
    [ProducesResponseType(typeof(object), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<object>> CreateUser([FromBody] CreateUserDto createDto)
    {
        // REST Principle: Model validation is handled by ASP.NET Core's model binding.
        // If validation fails, the framework returns 400 Bad Request automatically.
        // We can add custom validation here if needed.
        
        if (!ModelState.IsValid)
        {
            var errors = ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .ToDictionary(
                    kvp => kvp.Key,
                    kvp => kvp.Value!.Errors.Select(e => e.ErrorMessage).ToArray());
            
            return UnprocessableEntity(new ErrorResponse
            {
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                Title = "Validation Error",
                Status = StatusCodes.Status422UnprocessableEntity,
                Detail = "One or more validation errors occurred.",
                Instance = HttpContext.Request.Path,
                Errors = errors
            });
        }
        
        var user = await _userService.CreateUserAsync(createDto);
        
        // REST Principle: 201 Created status code for successful resource creation.
        // Location header points to the newly created resource, enabling HATEOAS principles.
        // We use the default view for the response.
        var defaultView = _viewService.GetDefaultView();
        var userDto = await _userService.GetUserByIdAsync(user.Id, defaultView);
        
        return CreatedAtAction(
            nameof(GetUser),
            new { id = user.Id },
            userDto);
    }
    
    /// <summary>
    /// PUT /api/users/{id} - Replace an entire user resource.
    /// REST Principle: PUT is idempotent and replaces the entire resource.
    /// All fields must be provided (unlike PATCH which allows partial updates).
    /// 
    /// Async Programming Principle: Async operations prevent thread blocking during database updates,
    /// allowing better resource utilization and improved scalability.
    /// </summary>
    /// <param name="id">User identifier.</param>
    /// <param name="updateDto">Complete user data (all fields required).</param>
    /// <returns>Updated user.</returns>
    /// <response code="200">User successfully updated.</response>
    /// <response code="404">User not found.</response>
    /// <response code="422">Validation errors.</response>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<object>> UpdateUser(int id, [FromBody] UpdateUserDto updateDto)
    {
        // REST Principle: PUT requires all fields, but for simplicity in this learning example,
        // we're using the same DTO as PATCH. In production, you'd have separate DTOs.
        
        if (!ModelState.IsValid)
        {
            var errors = ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .ToDictionary(
                    kvp => kvp.Key,
                    kvp => kvp.Value!.Errors.Select(e => e.ErrorMessage).ToArray());
            
            return UnprocessableEntity(new ErrorResponse
            {
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                Title = "Validation Error",
                Status = StatusCodes.Status422UnprocessableEntity,
                Detail = "One or more validation errors occurred.",
                Instance = HttpContext.Request.Path,
                Errors = errors
            });
        }
        
        var user = await _userService.UpdateUserAsync(id, updateDto);
        
        if (user == null)
        {
            return NotFound(new ErrorResponse
            {
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.4",
                Title = "User Not Found",
                Status = StatusCodes.Status404NotFound,
                Detail = $"User with ID {id} was not found.",
                Instance = HttpContext.Request.Path
            });
        }
        
        // REST Principle: 200 OK for successful PUT (resource replaced).
        var defaultView = _viewService.GetDefaultView();
        var userDto = await _userService.GetUserByIdAsync(user.Id, defaultView);
        
        return Ok(userDto);
    }
    
    /// <summary>
    /// PATCH /api/users/{id} - Partially update a user resource.
    /// REST Principle: PATCH allows partial updates. Only provided fields are updated.
    /// This is more efficient than PUT when only a few fields need to change.
    /// 
    /// Async Programming Principle: Partial updates still benefit from async patterns,
    /// especially when validation or business logic involves I/O operations.
    /// </summary>
    /// <param name="id">User identifier.</param>
    /// <param name="updateDto">Partial user data (only fields to update).</param>
    /// <returns>Updated user.</returns>
    /// <response code="200">User successfully updated.</response>
    /// <response code="404">User not found.</response>
    /// <response code="422">Validation errors.</response>
    [HttpPatch("{id}")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<object>> PatchUser(int id, [FromBody] UpdateUserDto updateDto)
    {
        // REST Principle: PATCH semantics - partial update, so validation is more lenient.
        // We only validate fields that are actually provided.
        
        var user = await _userService.UpdateUserAsync(id, updateDto);
        
        if (user == null)
        {
            return NotFound(new ErrorResponse
            {
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.4",
                Title = "User Not Found",
                Status = StatusCodes.Status404NotFound,
                Detail = $"User with ID {id} was not found.",
                Instance = HttpContext.Request.Path
            });
        }
        
        // REST Principle: 200 OK for successful PATCH.
        var defaultView = _viewService.GetDefaultView();
        var userDto = await _userService.GetUserByIdAsync(user.Id, defaultView);
        
        return Ok(userDto);
    }
    
    /// <summary>
    /// DELETE /api/users/{id} - Delete a user resource.
    /// REST Principle: DELETE removes resources. Should be idempotent (deleting non-existent
    /// resource should not error, but return 404 to indicate it doesn't exist).
    /// 
    /// Async Programming Principle: Delete operations are I/O-bound and should be async.
    /// This ensures the server can handle other requests while waiting for the database.
    /// </summary>
    /// <param name="id">User identifier.</param>
    /// <returns>No content on success.</returns>
    /// <response code="204">User successfully deleted.</response>
    /// <response code="404">User not found.</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var deleted = await _userService.DeleteUserAsync(id);
        
        // REST Principle: 404 Not Found if resource doesn't exist.
        // Some APIs return 204 even if resource doesn't exist (idempotent), but
        // returning 404 is more informative and follows REST best practices.
        if (!deleted)
        {
            return NotFound(new ErrorResponse
            {
                Type = "https://tools.ietf.org/html/rfc7231#section-6.5.4",
                Title = "User Not Found",
                Status = StatusCodes.Status404NotFound,
                Detail = $"User with ID {id} was not found.",
                Instance = HttpContext.Request.Path
            });
        }
        
        // REST Principle: 204 No Content for successful DELETE (no response body needed).
        return NoContent();
    }
}
