# Movie API

A production-ready ASP.NET Core 9.0 Web API for managing movies, built with MongoDB, Swagger/OpenAPI documentation, and comprehensive validation. This project demonstrates modern .NET development practices including the **Result Pattern** for error handling without exceptions.

## Key Features

### Result Pattern - No Exceptions! ✨

This API uses the **Result Pattern** throughout the codebase instead of throwing exceptions. This provides:

- **Predictable Error Handling**: All operations return a `Result<T>` or `Result` object
- **No Exception Overhead**: Better performance by avoiding expensive exception throwing
- **Explicit Error Messages**: Errors are returned as structured data with clear messages
- **Type Safety**: Compiler ensures you handle both success and failure cases

#### Example: Result Pattern in Action

**Service Layer** (Services/MovieService.cs):
```csharp
public async Task<Result<Movie>> GetByIdAsync(string id)
{
    try
    {
        if (string.IsNullOrWhiteSpace(id))
            return Result<Movie>.Failure("Movie ID cannot be empty");

        var movie = await _moviesCollection.Find(m => m.Id == id).FirstOrDefaultAsync();

        if (movie == null)
            return Result<Movie>.Failure($"Movie with ID '{id}' not found");

        return Result<Movie>.Success(movie);
    }
    catch (Exception ex)
    {
        return Result<Movie>.Failure($"Error retrieving movie: {ex.Message}");
    }
}
```

**Controller Layer** (Controllers/MoviesController.cs):
```csharp
[HttpGet("{id}")]
public async Task<IActionResult> GetById(string id)
{
    var result = await _movieService.GetByIdAsync(id);

    if (!result.IsSuccess)
        return NotFound(new { errors = result.GetAllErrors() });

    return Ok(result.Value);
}
```

**API Response** - Success:
```json
{
  "id": "507f1f77bcf86cd799439011",
  "title": "Inception",
  "director": "Christopher Nolan",
  "releaseYear": 2010
}
```

**API Response** - Failure:
```json
{
  "errors": [
    "Movie with ID '507f1f77bcf86cd799439011' not found"
  ]
}
```

### Other Features

- **MongoDB Integration**: NoSQL database with async operations
- **Swagger/OpenAPI**: Interactive API documentation
- **Data Validation**: Comprehensive validation using attributes
- **Automatic Seeding**: Database populated with 12 sample movies on first run
- **Docker Support**: Fully containerized with docker-compose
- **Structured Logging**: Built-in logging throughout the application

## Technology Stack

- **.NET 9.0** - Latest ASP.NET Core
- **MongoDB.Driver 3.5.0** - Official MongoDB driver
- **Swashbuckle.AspNetCore 7.2.0** - Swagger/OpenAPI documentation
- **Docker & Docker Compose** - Containerization

## Project Structure

```
MovieApi/
├── Common/
│   └── Result.cs                    # Result pattern implementation
├── Configuration/
│   └── MongoDbSettings.cs          # MongoDB configuration
├── Controllers/
│   └── MoviesController.cs         # REST API endpoints
├── Data/
│   ├── DatabaseSeeder.cs           # Database seeding logic
│   └── SeedData.cs                 # Sample movie data
├── Models/
│   └── Movie.cs                    # Movie entity with validation
├── Services/
│   ├── IMovieService.cs            # Service interface
│   └── MovieService.cs             # Service implementation (uses Result pattern)
├── Program.cs                       # Application entry point
├── appsettings.json                # Configuration
├── Dockerfile                       # Docker configuration
└── docker-compose.yml              # Multi-container setup
```

## Getting Started

### Prerequisites

- Docker and Docker Compose installed
- OR .NET 9.0 SDK and MongoDB installed locally

### Option 1: Run with Docker (Recommended)

This is the easiest way to run the application. Docker Compose will start both the API and MongoDB containers.

```bash
# Navigate to the project directory
cd MovieApi

# Build and start all containers
docker-compose up --build

# The API will be available at:
# http://localhost:8080
```

**What happens:**
1. MongoDB container starts on port 27017
2. API container builds and starts on port 8080
3. Database automatically seeds with 12 sample movies
4. Swagger UI is available at http://localhost:8080

To stop the containers:
```bash
docker-compose down
```

To stop and remove all data:
```bash
docker-compose down -v
```

### Option 2: Run Locally

```bash
# Start MongoDB (if not running)
docker run -d -p 27017:27017 --name mongodb mongo:latest

# Restore dependencies
dotnet restore

# Run the application
dotnet run

# The API will be available at:
# https://localhost:5001
# http://localhost:5000
```

## API Documentation - Swagger UI

Once the application is running, access the **interactive Swagger UI** at:

- **Docker**: http://localhost:8080
- **Local**: http://localhost:5000 or https://localhost:5001

The Swagger UI provides:
- Complete API documentation
- Interactive endpoint testing
- Request/response examples
- Schema definitions
- Validation requirements

## API Endpoints

### Movies

| Method | Endpoint | Description | Returns |
|--------|----------|-------------|---------|
| GET | `/api/movies` | Get all movies | 200 OK |
| GET | `/api/movies/{id}` | Get movie by ID | 200 OK / 404 Not Found |
| POST | `/api/movies` | Create new movie | 201 Created / 400 Bad Request |
| PUT | `/api/movies/{id}` | Update movie | 200 OK / 404 Not Found |
| DELETE | `/api/movies/{id}` | Delete movie | 204 No Content / 404 Not Found |
| GET | `/api/movies/search?title={title}` | Search by title | 200 OK |
| GET | `/api/movies/genre/{genre}` | Filter by genre | 200 OK |

### Example: Create a Movie

**Request:**
```bash
curl -X POST http://localhost:8080/api/movies \
  -H "Content-Type: application/json" \
  -d '{
    "title": "The Matrix",
    "description": "A computer hacker learns about the true nature of reality.",
    "director": "Lana Wachowski",
    "releaseYear": 1999,
    "genres": ["Action", "Sci-Fi"],
    "rating": 8.7,
    "durationMinutes": 136,
    "actors": ["Keanu Reeves", "Laurence Fishburne"]
  }'
```

**Response (Success - 201 Created):**
```json
{
  "id": "507f1f77bcf86cd799439011",
  "title": "The Matrix",
  "description": "A computer hacker learns about the true nature of reality.",
  "director": "Lana Wachowski",
  "releaseYear": 1999,
  "genres": ["Action", "Sci-Fi"],
  "rating": 8.7,
  "durationMinutes": 136,
  "actors": ["Keanu Reeves", "Laurence Fishburne"],
  "createdAt": "2024-01-15T10:30:00Z"
}
```

**Response (Validation Error - 400 Bad Request):**
```json
{
  "errors": [
    "Title is required",
    "Release year must be between 1888 and 2100"
  ]
}
```

## Validation Rules

The Movie model includes comprehensive validation:

- **Title**: Required, 1-200 characters
- **Description**: Optional, max 1000 characters
- **Director**: Required, 2-100 characters
- **ReleaseYear**: Required, 1888-2100
- **Genres**: Required, at least one genre
- **Rating**: 0-10
- **DurationMinutes**: 1-600 minutes
- **Actors**: Optional list

## Sample Data

The database is automatically seeded with 12 popular movies including:
- The Shawshank Redemption (1994)
- The Godfather (1972)
- The Dark Knight (2008)
- Inception (2010)
- Pulp Fiction (1994)
- And 7 more classics!

Seeding only occurs once. If the database already contains movies, seeding is skipped.

## Result Pattern Deep Dive

### Why Result Pattern?

Traditional exception-based error handling:
```csharp
// ❌ Traditional way - exceptions are expensive
public async Task<Movie> GetByIdAsync(string id)
{
    if (string.IsNullOrWhiteSpace(id))
        throw new ArgumentException("ID is required");

    var movie = await _collection.FindAsync(id);
    if (movie == null)
        throw new NotFoundException("Movie not found");

    return movie;
}
```

Result pattern approach:
```csharp
// ✅ Result pattern - no exceptions, explicit handling
public async Task<Result<Movie>> GetByIdAsync(string id)
{
    if (string.IsNullOrWhiteSpace(id))
        return Result<Movie>.Failure("ID is required");

    var movie = await _collection.FindAsync(id);
    if (movie == null)
        return Result<Movie>.Failure("Movie not found");

    return Result<Movie>.Success(movie);
}
```

### Result<T> Class Structure

Located in `Common/Result.cs`:

```csharp
public class Result<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public string? Error { get; }
    public List<string>? Errors { get; }

    public static Result<T> Success(T value);
    public static Result<T> Failure(string error);
    public static Result<T> Failure(List<string> errors);
    public List<string> GetAllErrors();
}
```

### Benefits in This Project

1. **Consistency**: All service methods return Results
2. **No Try-Catch Bloat**: Controllers don't need extensive try-catch blocks
3. **Better Testing**: Easy to test success and failure paths
4. **Clear API Responses**: Errors are always in the same format
5. **Performance**: No exception stack trace overhead

## Development

### Build the Project

```bash
dotnet build
```

### Run Tests (when added)

```bash
dotnet test
```

### View Logs

```bash
# Docker
docker-compose logs -f movieapi

# Local
# Logs appear in the console
```

## Configuration

Configuration is managed through `appsettings.json` and environment variables.

### MongoDB Settings

**Local Development** (`appsettings.Development.json`):
```json
{
  "MongoDbSettings": {
    "ConnectionString": "mongodb://localhost:27017",
    "DatabaseName": "MovieDb",
    "MoviesCollectionName": "Movies"
  }
}
```

**Docker** (configured in `docker-compose.yml`):
```yaml
environment:
  - MongoDbSettings__ConnectionString=mongodb://mongodb:27017
  - MongoDbSettings__DatabaseName=MovieDb
  - MongoDbSettings__MoviesCollectionName=Movies
```

## Docker Details

### Container Architecture

The `docker-compose.yml` defines two services:

1. **mongodb**: MongoDB 7.x container
   - Port: 27017
   - Volume: `mongodb_data` for persistence
   - Health check: Ensures MongoDB is ready before starting API

2. **movieapi**: ASP.NET Core API container
   - Port: 8080
   - Depends on: mongodb (waits for health check)
   - Auto-restart: Always

### Docker Commands

```bash
# Start containers
docker-compose up

# Start in detached mode (background)
docker-compose up -d

# View logs
docker-compose logs -f

# Stop containers
docker-compose down

# Rebuild containers
docker-compose up --build

# Remove volumes (delete data)
docker-compose down -v

# View running containers
docker ps
```

## Troubleshooting

### API won't connect to MongoDB

**Local Development:**
```bash
# Check if MongoDB is running
docker ps | grep mongo

# Start MongoDB if not running
docker run -d -p 27017:27017 --name mongodb mongo:latest
```

**Docker:**
```bash
# Check container logs
docker-compose logs mongodb

# Restart containers
docker-compose restart
```

### Port already in use

If port 8080 is already in use, edit `docker-compose.yml`:
```yaml
ports:
  - "8081:8080"  # Change host port to 8081
```

### Cannot access Swagger UI

- Docker: Make sure you're using `http://localhost:8080` (not https)
- Local: Try both `http://localhost:5000` and `https://localhost:5001`

## Learning Resources

This project demonstrates:

- **Result Pattern**: See `Common/Result.cs` and all `Services/*.cs` files
- **Repository Pattern**: See `Services/MovieService.cs`
- **Dependency Injection**: See `Program.cs` service registration
- **Validation Attributes**: See `Models/Movie.cs`
- **MongoDB with C#**: See `Services/MovieService.cs`
- **Swagger/OpenAPI**: See `Program.cs` Swagger configuration
- **Docker Multi-Container**: See `docker-compose.yml`

## Next Steps

Potential enhancements for learning:
- Add authentication (JWT)
- Implement unit tests
- Add pagination for GET endpoints
- Implement caching (Redis)
- Add filtering and sorting
- Create a GraphQL endpoint
- Add health check endpoints

## License

This project is for educational purposes.

## Author

Created as a learning project to demonstrate modern ASP.NET Core development with MongoDB and the Result pattern.
