namespace RestfulApi.Services;

/// <summary>
/// Service for managing and validating view configurations.
/// REST Principle: Views are predefined on the server to prevent clients from
/// requesting arbitrary column combinations. This gives us control over what
/// data is exposed and prevents over-fetching/under-fetching issues.
/// </summary>
public interface IViewConfigurationService
{
    /// <summary>
    /// Validates if a view name is allowed.
    /// REST Principle: Server-side validation ensures only predefined views
    /// can be requested, maintaining API contract and security.
    /// </summary>
    bool IsValidView(string? viewName);
    
    /// <summary>
    /// Gets the default view name if none is provided.
    /// REST Principle: Providing a default view ensures predictable behavior
    /// when clients don't specify a view parameter.
    /// </summary>
    string GetDefaultView();
    
    /// <summary>
    /// Gets all available view names.
    /// REST Principle: This could be exposed via an OPTIONS endpoint to help
    /// clients discover available views dynamically.
    /// </summary>
    IEnumerable<string> GetAvailableViews();
}
