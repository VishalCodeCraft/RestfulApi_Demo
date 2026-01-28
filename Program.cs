using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using RestfulApi.Configuration;
using RestfulApi.Data;
using RestfulApi.Middleware;
using RestfulApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// REST Principle: Services are registered here to enable dependency injection,
// which supports loose coupling and testability - important for scalable REST APIs.
builder.Services.AddControllers();

// REST Principle: Configure strongly-typed settings using Options pattern
// This provides type safety and better IntelliSense compared to IConfiguration
builder.Services.Configure<ApiSettings>(
    builder.Configuration.GetSection("ApiSettings"));

// REST Principle: Register Entity Framework Core with SQLite
// Async Programming Principle: EF Core provides async methods for all database operations
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") 
        ?? "Data Source=restfulapi.db"));

// Register application services
// REST Principle: Service layer separation allows controllers to focus on HTTP concerns
// (status codes, request/response formatting) while business logic stays in services.
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IViewConfigurationService, ViewConfigurationService>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
// REST Principle: OpenAPI/Swagger documentation helps clients understand the API contract
// and ensures consistent API design, which is crucial for RESTful services.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "RESTful API - Learning Project",
        Version = "v1",
        Description = "A comprehensive RESTful API demonstrating REST principles, predefined views, pagination, filtering, sorting, and centralized error handling.",
        Contact = new OpenApiContact
        {
            Name = "API Support",
            Email = "support@example.com"
        }
    });
    
    // REST Principle: Include XML comments in Swagger for better API documentation
    // This helps developers understand the API without reading source code.
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
});

// Register application services
// REST Principle: Service layer separation allows controllers to focus on HTTP concerns
// (status codes, request/response formatting) while business logic stays in services.
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IViewConfigurationService, ViewConfigurationService>();

var app = builder.Build();

// REST Principle: Ensure database is created and seeded
// Async Programming Principle: Database operations are async
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        
        // Async Programming Principle: DatabaseEnsureCreatedAsync is async
        // In production, you'd use migrations instead: await context.Database.MigrateAsync();
        await context.Database.EnsureCreatedAsync();
        
        // Async Programming Principle: SeedAsync is async
        await DatabaseSeeder.SeedAsync(context);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
    }
}

// Configure the HTTP request pipeline.
// REST Principle: Middleware order matters. Error handling should be early to catch
// all exceptions, while CORS should be configured appropriately for cross-origin requests.

// REST Principle: Swagger UI is enabled for all environments in this learning project.
// In production, you might want to restrict this to development/staging only.
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "RESTful API v1");
    c.RoutePrefix = string.Empty; // Set Swagger UI at the app's root (optional - comment out to use /swagger)
    c.DisplayRequestDuration(); // Show request duration in Swagger UI
    c.EnableDeepLinking(); // Enable deep linking for tags and operations
    c.EnableFilter(); // Enable filtering by tag
    c.EnableValidator(); // Enable client-side validation
});

// REST Principle: Centralized error handling ensures consistent error response format
// across all endpoints, which is a key REST best practice for predictable API behavior.
app.UseMiddleware<ErrorHandlingMiddleware>();

app.UseHttpsRedirection();

// REST Principle: Authorization middleware would go here if authentication is needed.
// For a learning API, we'll keep it simple, but in production, authentication is critical.

app.UseAuthorization();

// REST Principle: Controllers handle routing and HTTP protocol concerns.
// They delegate business logic to services, maintaining separation of concerns.
app.MapControllers();

app.Run();
