using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MovieApi.Common;
using MovieApi.Configuration;
using MovieApi.Models;

namespace MovieApi.Services;

/// <summary>
/// Service for managing movie operations with MongoDB
/// </summary>
public class MovieService : IMovieService
{
    private readonly IMongoCollection<Movie> _moviesCollection;

    public MovieService(IOptions<MongoDbSettings> mongoDbSettings)
    {
        var client = new MongoClient(mongoDbSettings.Value.ConnectionString);
        var database = client.GetDatabase(mongoDbSettings.Value.DatabaseName);
        _moviesCollection = database.GetCollection<Movie>(mongoDbSettings.Value.MoviesCollectionName);
    }

    public async Task<Result<List<Movie>>> GetAllAsync()
    {
        try
        {
            var movies = await _moviesCollection.Find(_ => true).ToListAsync();
            return Result<List<Movie>>.Success(movies);
        }
        catch (Exception ex)
        {
            return Result<List<Movie>>.Failure($"Error retrieving movies: {ex.Message}");
        }
    }

    public async Task<Result<Movie>> GetByIdAsync(string id)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return Result<Movie>.Failure("Movie ID cannot be empty");
            }

            var movie = await _moviesCollection.Find(m => m.Id == id).FirstOrDefaultAsync();

            if (movie == null)
            {
                return Result<Movie>.Failure($"Movie with ID '{id}' not found");
            }

            return Result<Movie>.Success(movie);
        }
        catch (Exception ex)
        {
            return Result<Movie>.Failure($"Error retrieving movie: {ex.Message}");
        }
    }

    public async Task<Result<Movie>> CreateAsync(Movie movie)
    {
        try
        {
            // Check if a movie with the same title and year already exists
            var existingMovie = await _moviesCollection
                .Find(m => m.Title == movie.Title && m.ReleaseYear == movie.ReleaseYear)
                .FirstOrDefaultAsync();

            if (existingMovie != null)
            {
                return Result<Movie>.Failure($"A movie with title '{movie.Title}' and release year {movie.ReleaseYear} already exists");
            }

            movie.CreatedAt = DateTime.UtcNow;
            movie.UpdatedAt = null;

            await _moviesCollection.InsertOneAsync(movie);
            return Result<Movie>.Success(movie);
        }
        catch (Exception ex)
        {
            return Result<Movie>.Failure($"Error creating movie: {ex.Message}");
        }
    }

    public async Task<Result<Movie>> UpdateAsync(string id, Movie movie)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return Result<Movie>.Failure("Movie ID cannot be empty");
            }

            var existingMovie = await _moviesCollection.Find(m => m.Id == id).FirstOrDefaultAsync();

            if (existingMovie == null)
            {
                return Result<Movie>.Failure($"Movie with ID '{id}' not found");
            }

            // Check if another movie with the same title and year exists
            var duplicateMovie = await _moviesCollection
                .Find(m => m.Title == movie.Title && m.ReleaseYear == movie.ReleaseYear && m.Id != id)
                .FirstOrDefaultAsync();

            if (duplicateMovie != null)
            {
                return Result<Movie>.Failure($"Another movie with title '{movie.Title}' and release year {movie.ReleaseYear} already exists");
            }

            movie.Id = id;
            movie.CreatedAt = existingMovie.CreatedAt;
            movie.UpdatedAt = DateTime.UtcNow;

            await _moviesCollection.ReplaceOneAsync(m => m.Id == id, movie);
            return Result<Movie>.Success(movie);
        }
        catch (Exception ex)
        {
            return Result<Movie>.Failure($"Error updating movie: {ex.Message}");
        }
    }

    public async Task<Result> DeleteAsync(string id)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return Result.Failure("Movie ID cannot be empty");
            }

            var result = await _moviesCollection.DeleteOneAsync(m => m.Id == id);

            if (result.DeletedCount == 0)
            {
                return Result.Failure($"Movie with ID '{id}' not found");
            }

            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Failure($"Error deleting movie: {ex.Message}");
        }
    }

    public async Task<Result<List<Movie>>> SearchByTitleAsync(string title)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                return Result<List<Movie>>.Failure("Search title cannot be empty");
            }

            var filter = Builders<Movie>.Filter.Regex(m => m.Title, new MongoDB.Bson.BsonRegularExpression(title, "i"));
            var movies = await _moviesCollection.Find(filter).ToListAsync();

            return Result<List<Movie>>.Success(movies);
        }
        catch (Exception ex)
        {
            return Result<List<Movie>>.Failure($"Error searching movies: {ex.Message}");
        }
    }

    public async Task<Result<List<Movie>>> GetByGenreAsync(string genre)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(genre))
            {
                return Result<List<Movie>>.Failure("Genre cannot be empty");
            }

            var filter = Builders<Movie>.Filter.AnyEq(m => m.Genres, genre);
            var movies = await _moviesCollection.Find(filter).ToListAsync();

            return Result<List<Movie>>.Success(movies);
        }
        catch (Exception ex)
        {
            return Result<List<Movie>>.Failure($"Error retrieving movies by genre: {ex.Message}");
        }
    }
}
