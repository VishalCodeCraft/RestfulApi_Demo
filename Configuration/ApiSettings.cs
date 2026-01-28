namespace RestfulApi.Configuration;

/// <summary>
/// Strongly-typed configuration class for API settings.
/// REST Principle: Using a configuration class instead of directly accessing IConfiguration
/// provides type safety, better IntelliSense, and makes configuration easier to test and maintain.
/// 
/// This follows the Options pattern in ASP.NET Core, which is the recommended approach.
/// </summary>
public class ApiSettings
{
    /// <summary>
    /// Default page size for pagination.
    /// REST Principle: Prevents clients from requesting unbounded collections.
    /// </summary>
    public int DefaultPageSize { get; set; } = 10;
    
    /// <summary>
    /// Maximum allowed page size.
    /// REST Principle: Prevents resource exhaustion from large page requests.
    /// </summary>
    public int MaxPageSize { get; set; } = 100;
    
    /// <summary>
    /// Default view name when no view is specified.
    /// REST Principle: Provides predictable default behavior for clients.
    /// </summary>
    public string DefaultView { get; set; } = "summary";
}
