using Microsoft.Extensions.Configuration;

namespace RestfulApi.Services;

/// <summary>
/// Implementation of view configuration service.
/// REST Principle: Views are defined as constants here, making them easy to
/// maintain and ensuring consistency. In a larger system, these might come
/// from a database or configuration file, but for learning purposes, constants
/// demonstrate the concept clearly.
/// </summary>
public class ViewConfigurationService : IViewConfigurationService
{
    // REST Principle: Predefined view names as constants prevent typos
    // and make the API contract explicit. Clients can only request these views.
    public const string ViewSummary = "summary";
    public const string ViewDetailed = "detailed";
    public const string ViewPublic = "public";
    public const string ViewInternal = "internal";
    
    private readonly IConfiguration _configuration;
    private readonly HashSet<string> _validViews;
    
    public ViewConfigurationService(IConfiguration configuration)
    {
        _configuration = configuration;
        
        // REST Principle: All valid views are defined in one place.
        // This makes it easy to add new views or remove deprecated ones.
        _validViews = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ViewSummary,
            ViewDetailed,
            ViewPublic,
            ViewInternal
        };
    }
    
    /// <summary>
    /// Validates view name against predefined list.
    /// REST Principle: Case-insensitive comparison makes the API more
    /// user-friendly while maintaining strict validation.
    /// </summary>
    public bool IsValidView(string? viewName)
    {
        if (string.IsNullOrWhiteSpace(viewName))
            return false;
            
        return _validViews.Contains(viewName);
    }
    
    /// <summary>
    /// Gets default view from configuration.
    /// REST Principle: Defaults should be configurable, not hardcoded,
    /// to allow different environments to have different defaults.
    /// </summary>
    public string GetDefaultView()
    {
        return _configuration["ApiSettings:DefaultView"] ?? ViewSummary;
    }
    
    /// <summary>
    /// Returns all available view names.
    /// REST Principle: This enables API discovery and helps clients
    /// understand what views are available without trial and error.
    /// </summary>
    public IEnumerable<string> GetAvailableViews()
    {
        return _validViews;
    }
}
