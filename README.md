# RESTful API - Learning Project

A comprehensive .NET Web API implementation demonstrating REST principles, predefined views, pagination, filtering, sorting, and centralized error handling.

## Table of Contents

- [Overview](#overview)
- [REST Principles Implemented](#rest-principles-implemented)
- [Project Structure](#project-structure)
- [Predefined Views System](#predefined-views-system)
- [API Endpoints](#api-endpoints)
- [Request & Response Examples](#request--response-examples)
- [Error Handling](#error-handling)
- [Running the Project](#running-the-project)

## Overview

This API demonstrates best practices for building RESTful APIs in .NET, with a focus on:

- **Proper HTTP Verbs**: GET, POST, PUT, PATCH, DELETE
- **Resource-based URLs**: `/api/users` (not `/api/getUsers`)
- **Proper Status Codes**: 200, 201, 400, 404, 422, 500
- **Predefined Views**: Server-controlled data shapes to prevent over-fetching/under-fetching
- **Pagination, Filtering, Sorting**: REST-compliant query parameters
- **Centralized Error Handling**: Consistent error response format
- **Asynchronous Programming**: Proper async/await patterns with Entity Framework Core
- **SQLite Database**: Real database with Entity Framework Core (no in-memory storage)
- **Strongly-Typed Configuration**: Options pattern for API settings
- **Database Seeding**: Automatic data seeding on application startup

## REST Principles Implemented

### 1. Resource-Based URLs
- ✅ `/api/users` - Collection endpoint
- ✅ `/api/users/{id}` - Single resource endpoint
- ❌ NOT `/api/getUsers` or `/api/userActions` (verbs in URLs are anti-REST)

### 2. HTTP Verbs
- **GET**: Retrieve resources (read-only, idempotent)
- **POST**: Create new resources
- **PUT**: Replace entire resource (idempotent)
- **PATCH**: Partially update resource (idempotent)
- **DELETE**: Remove resource (idempotent)

### 3. Status Codes
- **200 OK**: Successful GET, PUT, PATCH
- **201 Created**: Successful POST (with Location header)
- **204 No Content**: Successful DELETE
- **400 Bad Request**: Invalid request parameters
- **404 Not Found**: Resource doesn't exist
- **422 Unprocessable Entity**: Validation errors
- **500 Internal Server Error**: Server errors

### 4. Predefined Views
Views are **server-defined** to prevent:
- **Over-fetching**: Clients receiving unnecessary data
- **Under-fetching**: Clients not getting needed data
- **Security issues**: Sensitive data exposure

## Project Structure

```
RestfulApi/
├── Controllers/
│   └── UsersController.cs          # RESTful endpoints
├── Models/
│   ├── User.cs                      # Domain model
│   └── DTOs/                        # Data Transfer Objects
│       ├── UserSummaryDto.cs        # Summary view
│       ├── UserDetailedDto.cs       # Detailed view
│       ├── UserPublicDto.cs         # Public view
│       ├── UserInternalDto.cs       # Internal view
│       ├── CreateUserDto.cs         # POST request DTO
│       ├── UpdateUserDto.cs         # PUT/PATCH request DTO
│       ├── PagedResponse.cs         # Pagination wrapper
│       └── ErrorResponse.cs         # Error response format
├── Services/
│   ├── IUserService.cs              # User service interface
│   ├── UserService.cs               # User business logic
│   ├── IViewConfigurationService.cs # View configuration interface
│   └── ViewConfigurationService.cs  # View validation & config
├── Middleware/
│   └── ErrorHandlingMiddleware.cs   # Centralized error handling
├── Program.cs                        # Application entry point
├── appsettings.json                 # Configuration
└── RestfulApi.csproj                # Project file
```

## Predefined Views System

### Why Predefined Views?

**REST Principle**: Views are defined on the server, not by clients. This ensures:
1. **API Contract Stability**: Views don't change unexpectedly
2. **Security**: Sensitive fields are never exposed inappropriately
3. **Performance**: Only necessary data is transferred
4. **Maintainability**: View logic is centralized

### Available Views

| View | Description | Use Case |
|------|-------------|----------|
| `summary` | Minimal fields (Id, FirstName, LastName, Email) | List views, dropdowns, search results |
| `detailed` | Comprehensive public information | Detail pages, forms, full profiles |
| `public` | Safe public information only | Public profiles, cached data |
| `internal` | All fields including sensitive data | Admin panels, internal systems |

### View Configuration

Views are defined in `ViewConfigurationService.cs`:

```csharp
public const string ViewSummary = "summary";
public const string ViewDetailed = "detailed";
public const string ViewPublic = "public";
public const string ViewInternal = "internal";
```

**Invalid views return 400 Bad Request** with a list of available views.

## API Endpoints

### GET /api/users
Retrieve a paginated, filtered, and sorted collection of users.

**Query Parameters:**
- `view` (optional): View name (`summary`, `detailed`, `public`, `internal`). Default: `summary`
- `pageNumber` (optional): Page number. Default: `1`
- `pageSize` (optional): Items per page. Default: `10`, Max: `100`
- `sortBy` (optional): Field to sort by (`firstName`, `lastName`, `email`, `city`, `createdAt`)
- `sortOrder` (optional): Sort direction (`asc` or `desc`). Default: `asc`
- `filter` (optional): Search term (searches firstName, lastName, email, city)

**Response:** `200 OK` with `PagedResponse<object>`

### GET /api/users/{id}
Retrieve a single user by ID.

**Query Parameters:**
- `view` (optional): View name. Default: `summary`

**Response:** `200 OK` with user object, or `404 Not Found`

### POST /api/users
Create a new user.

**Request Body:** `CreateUserDto`

**Response:** `201 Created` with Location header and created user

### PUT /api/users/{id}
Replace entire user resource.

**Request Body:** `UpdateUserDto` (all fields should be provided)

**Response:** `200 OK` with updated user, or `404 Not Found`

### PATCH /api/users/{id}
Partially update a user resource.

**Request Body:** `UpdateUserDto` (only fields to update)

**Response:** `200 OK` with updated user, or `404 Not Found`

### DELETE /api/users/{id}
Delete a user resource.

**Response:** `204 No Content` on success, or `404 Not Found`

## Request & Response Examples

### Example 1: Get Users with Summary View

**Request:**
```http
GET /api/users?view=summary&pageNumber=1&pageSize=10 HTTP/1.1
Host: localhost:5000
```

**Response:**
```json
{
  "data": [
    {
      "id": 1,
      "firstName": "John",
      "lastName": "Doe",
      "email": "john.doe@example.com"
    },
    {
      "id": 2,
      "firstName": "Jane",
      "lastName": "Smith",
      "email": "jane.smith@example.com"
    }
  ],
  "pageNumber": 1,
  "pageSize": 10,
  "totalCount": 3,
  "totalPages": 1,
  "hasPreviousPage": false,
  "hasNextPage": false
}
```

### Example 2: Get User with Detailed View

**Request:**
```http
GET /api/users/1?view=detailed HTTP/1.1
Host: localhost:5000
```

**Response:**
```json
{
  "id": 1,
  "firstName": "John",
  "lastName": "Doe",
  "email": "john.doe@example.com",
  "phoneNumber": "+1-555-0101",
  "dateOfBirth": "1990-05-15T00:00:00Z",
  "address": "123 Main St",
  "city": "New York",
  "country": "USA",
  "postalCode": "10001",
  "createdAt": "2024-01-15T10:30:00Z",
  "isActive": true
}
```

### Example 3: Get User with Public View

**Request:**
```http
GET /api/users/1?view=public HTTP/1.1
Host: localhost:5000
```

**Response:**
```json
{
  "id": 1,
  "firstName": "John",
  "lastName": "Doe",
  "city": "New York",
  "country": "USA"
}
```

### Example 4: Get User with Internal View

**Request:**
```http
GET /api/users/1?view=internal HTTP/1.1
Host: localhost:5000
```

**Response:**
```json
{
  "id": 1,
  "firstName": "John",
  "lastName": "Doe",
  "email": "john.doe@example.com",
  "phoneNumber": "+1-555-0101",
  "dateOfBirth": "1990-05-15T00:00:00Z",
  "address": "123 Main St",
  "city": "New York",
  "country": "USA",
  "postalCode": "10001",
  "socialSecurityNumber": "123-45-6789",
  "salary": 75000.00,
  "createdAt": "2024-01-15T10:30:00Z",
  "updatedAt": null,
  "isActive": true,
  "internalNotes": "Key client contact"
}
```

### Example 5: Create User (POST)

**Request:**
```http
POST /api/users HTTP/1.1
Host: localhost:5000
Content-Type: application/json

{
  "firstName": "Alice",
  "lastName": "Williams",
  "email": "alice.williams@example.com",
  "phoneNumber": "+1-555-0104",
  "dateOfBirth": "1995-07-20T00:00:00Z",
  "address": "321 Elm St",
  "city": "Boston",
  "country": "USA",
  "postalCode": "02101",
  "socialSecurityNumber": "111-22-3333",
  "salary": 70000,
  "internalNotes": "New hire"
}
```

**Response:**
```http
HTTP/1.1 201 Created
Location: /api/users/4
Content-Type: application/json

{
  "id": 4,
  "firstName": "Alice",
  "lastName": "Williams",
  "email": "alice.williams@example.com"
}
```

### Example 6: Partial Update (PATCH)

**Request:**
```http
PATCH /api/users/1 HTTP/1.1
Host: localhost:5000
Content-Type: application/json

{
  "city": "San Francisco",
  "phoneNumber": "+1-555-9999"
}
```

**Response:**
```json
{
  "id": 1,
  "firstName": "John",
  "lastName": "Doe",
  "email": "john.doe@example.com"
}
```

### Example 7: Filtering and Sorting

**Request:**
```http
GET /api/users?view=summary&filter=john&sortBy=lastName&sortOrder=asc&pageNumber=1&pageSize=5 HTTP/1.1
Host: localhost:5000
```

**Response:**
```json
{
  "data": [
    {
      "id": 1,
      "firstName": "John",
      "lastName": "Doe",
      "email": "john.doe@example.com"
    }
  ],
  "pageNumber": 1,
  "pageSize": 5,
  "totalCount": 1,
  "totalPages": 1,
  "hasPreviousPage": false,
  "hasNextPage": false
}
```

## Error Handling

### Error Response Format

All errors follow RFC 7807 Problem Details format:

```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "Invalid View Parameter",
  "status": 400,
  "detail": "The view 'invalid' is not valid. Available views: summary, detailed, public, internal",
  "instance": "/api/users"
}
```

### Error Scenarios

#### Invalid View Parameter
```http
GET /api/users?view=invalid HTTP/1.1
```

**Response:**
```http
HTTP/1.1 400 Bad Request
Content-Type: application/json

{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "Invalid View Parameter",
  "status": 400,
  "detail": "The view 'invalid' is not valid. Available views: summary, detailed, public, internal",
  "instance": "/api/users"
}
```

#### Resource Not Found
```http
GET /api/users/999 HTTP/1.1
```

**Response:**
```http
HTTP/1.1 404 Not Found
Content-Type: application/json

{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.4",
  "title": "User Not Found",
  "status": 404,
  "detail": "User with ID 999 was not found.",
  "instance": "/api/users/999"
}
```

#### Validation Error
```http
POST /api/users HTTP/1.1
Content-Type: application/json

{
  "firstName": "",
  "email": "invalid-email"
}
```

**Response:**
```http
HTTP/1.1 422 Unprocessable Entity
Content-Type: application/json

{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "Validation Error",
  "status": 422,
  "detail": "One or more validation errors occurred.",
  "instance": "/api/users",
  "errors": {
    "firstName": ["The FirstName field is required."],
    "email": ["The Email field is not a valid e-mail address."]
  }
}
```

## Running the Project

### Prerequisites
- .NET 8.0 SDK or later
- Visual Studio 2022, VS Code, or any .NET IDE

### Steps

#### Option 1: Using Visual Studio
1. **Open the solution:**
   - Double-click `RestfulApi.sln` to open in Visual Studio
   - Or open Visual Studio → File → Open → Project/Solution → Select `RestfulApi.sln`

2. **Run the project:**
   - Press `F5` or click the "Run" button
   - The API will start and open in your default browser

3. **Access Swagger UI:**
   - Swagger UI is available at the root URL: `https://localhost:5001/` (or the port shown)
   - Alternative: `https://localhost:5001/swagger` (if RoutePrefix is changed)
   - Swagger UI provides interactive API documentation and testing

#### Option 2: Using Command Line
1. **Restore dependencies:**
   ```bash
   dotnet restore
   ```

2. **Build the solution:**
   ```bash
   dotnet build
   ```

3. **Run the application:**
   ```bash
   dotnet run
   ```

4. **Access Swagger UI:**
   - Navigate to `https://localhost:5001/` (or the port shown in console)
   - Alternative: `https://localhost:5001/swagger`
   - Swagger UI provides:
     - Interactive API documentation
     - Try-it-out functionality for all endpoints
     - Request/response examples
     - Schema definitions

### Swagger UI Features

The Swagger UI is configured with:
- **Request Duration Display**: Shows how long each request takes
- **Deep Linking**: Direct links to specific operations
- **Filtering**: Filter endpoints by tag
- **Client-side Validation**: Validates requests before sending
- **XML Comments**: Includes documentation from code comments

### Testing Endpoints

You can test endpoints using:
1. **Swagger UI** (Recommended for learning): Interactive interface at the root URL
2. **Postman**: Import the OpenAPI spec from `/swagger/v1/swagger.json`
3. **curl**: Use the examples below
4. **Any HTTP client**: Use the examples above as reference

### Example curl Commands

**Note:** Replace `https://localhost:5001` with the actual URL shown when you run the application.

```bash
# Get users with summary view
curl -X GET "https://localhost:5001/api/users?view=summary&pageNumber=1&pageSize=10"

# Get user by ID with detailed view
curl -X GET "https://localhost:5001/api/users/1?view=detailed"

# Create a new user
curl -X POST "https://localhost:5001/api/users" \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "Alice",
    "lastName": "Williams",
    "email": "alice@example.com",
    "phoneNumber": "+1-555-0104",
    "dateOfBirth": "1995-07-20T00:00:00Z",
    "address": "321 Elm St",
    "city": "Boston",
    "country": "USA",
    "postalCode": "02101",
    "socialSecurityNumber": "111-22-3333",
    "salary": 70000,
    "internalNotes": "New hire"
  }'

# Update user (PATCH)
curl -X PATCH "https://localhost:5001/api/users/1" \
  -H "Content-Type: application/json" \
  -d '{
    "city": "San Francisco"
  }'

# Delete user
curl -X DELETE "https://localhost:5001/api/users/1"
```

### Accessing Swagger/OpenAPI Documentation

- **Swagger UI**: `https://localhost:5001/` (root URL) or `https://localhost:5001/swagger`
- **OpenAPI JSON**: `https://localhost:5001/swagger/v1/swagger.json`
  - This JSON can be imported into Postman, Insomnia, or other API clients

## How Predefined Views Support REST Principles

### 1. **Prevents Over-fetching**
- Clients only receive data they need
- Reduces bandwidth and improves performance
- Example: Summary view for list pages doesn't include sensitive data

### 2. **Prevents Under-fetching**
- Views are designed to include all necessary related data
- Clients don't need multiple requests to get complete information
- Example: Detailed view includes all public fields in one response

### 3. **Security**
- Sensitive fields (SSN, salary) only in internal view
- Public view has minimal safe information
- Server controls what's exposed, not clients

### 4. **API Contract Stability**
- Views are versioned and controlled by server
- Clients can't break by requesting arbitrary fields
- Changes to views are intentional and documented

### 5. **Performance Optimization**
- Smaller payloads for summary views
- Database queries can be optimized per view
- Caching strategies can differ by view

### 6. **Scalability**
- Easy to add new views without breaking existing clients
- Views can be permission-based (future enhancement)
- Supports different client needs (mobile vs. web)

## Key Learning Points

1. **REST is about resources, not actions**: URLs represent resources, HTTP verbs represent actions
2. **Status codes matter**: They communicate the result of operations clearly
3. **Views prevent data issues**: Server-controlled views are better than client-controlled field selection
4. **Error handling should be consistent**: All errors follow the same format
5. **Separation of concerns**: Controllers handle HTTP, services handle business logic
6. **Pagination is essential**: Never return unbounded collections
7. **Idempotency matters**: GET, PUT, PATCH, DELETE should be idempotent
8. **Async programming is crucial**: Async/await patterns improve scalability by allowing threads to handle other requests while waiting for I/O operations

## Asynchronous Programming Principles

This API demonstrates proper async/await patterns throughout:

### Why Async?
- **Scalability**: Async operations release threads back to the thread pool while waiting for I/O (database, network calls)
- **Resource Efficiency**: A single thread can handle many concurrent requests
- **Non-blocking**: The server can process other requests while waiting for database operations

### Implementation Details

1. **All service methods are async**: `GetUsersAsync`, `GetUserByIdAsync`, `CreateUserAsync`, etc.
2. **Controllers use await**: All controller methods properly await service calls
3. **Entity Framework Core async methods**: Real async database operations using EF Core
4. **No locks needed**: EF Core handles concurrency, no manual thread synchronization required

### Example Pattern:
```csharp
// Controller
public async Task<ActionResult> GetUsers(...)
{
    // await releases thread while waiting for service
    var result = await _userService.GetUsersAsync(...);
    return Ok(result);
}

// Service
public async Task<PagedResponse<object>> GetUsersAsync(...)
{
    // Real async database query - releases thread during I/O
    var users = await _context.Users
        .Where(u => u.Email.Contains(filter))
        .OrderBy(u => u.LastName)
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync(); // This is where async I/O happens
    
    // Process data...
    return response;
}
```

### Real Async Database Operations:
- `ToListAsync()` - Executes query asynchronously, releases thread during database I/O
- `FindAsync()` - Async entity lookup by primary key
- `SaveChangesAsync()` - Async save operations
- `CountAsync()` - Async count operations
- `AnyAsync()` - Async existence checks
- `AddRangeAsync()` - Async bulk insert operations

All these operations release the thread, allowing the server to handle thousands of concurrent requests efficiently. The database operations are executed asynchronously at the database level, not in memory.

## Database Setup

This API uses **SQLite** as the database with **Entity Framework Core**.

### Automatic Setup
The database is automatically created and seeded when you first run the application. The SQLite database file (`restfulapi.db`) will be created in the project root directory.

### Database Features
- **Entity Framework Core**: Modern ORM with async support
- **SQLite**: Lightweight, file-based database (perfect for development and learning)
- **Automatic Seeding**: Sample data is automatically populated on first run
- **Migrations Ready**: Can be upgraded to use EF Core migrations for production

### Database File Location
- **Development**: `restfulapi.db` in the project root
- The database file is automatically created on first run
- To reset the database, simply delete the `restfulapi.db` file and restart the application

### Async Database Operations
All database operations use proper async/await patterns:
- `ToListAsync()` - Async query execution
- `FindAsync()` - Async entity lookup
- `SaveChangesAsync()` - Async save operations
- `CountAsync()` - Async count operations
- `AnyAsync()` - Async existence checks

These methods properly release threads during I/O, allowing the server to handle thousands of concurrent requests.

## Future Enhancements

- Authentication and authorization (protect internal view)
- EF Core Migrations for database schema management
- Caching strategies per view
- API versioning
- HATEOAS (Hypermedia as the Engine of Application State)
- Rate limiting
- Request validation attributes
- Unit and integration tests

## License

This is a learning project. Feel free to use and modify as needed.
