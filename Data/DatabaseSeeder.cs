using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MovieApi.Configuration;
using MovieApi.Models;

namespace MovieApi.Data;

/// <summary>
/// Seeds the database with initial data
/// </summary>
public class DatabaseSeeder
{
    private readonly IMongoCollection<Movie> _moviesCollection;
    private readonly ILogger<DatabaseSeeder> _logger;

    public DatabaseSeeder(IOptions<MongoDbSettings> mongoDbSettings, ILogger<DatabaseSeeder> logger)
    {
        var client = new MongoClient(mongoDbSettings.Value.ConnectionString);
        var database = client.GetDatabase(mongoDbSettings.Value.DatabaseName);
        _moviesCollection = database.GetCollection<Movie>(mongoDbSettings.Value.MoviesCollectionName);
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        try
        {
            // Check if database already has data
            var count = await _moviesCollection.CountDocumentsAsync(_ => true);

            if (count > 0)
            {
                _logger.LogInformation("Database already contains {Count} movies. Skipping seed.", count);
                return;
            }

            _logger.LogInformation("Seeding database with sample movies...");

            var seedMovies = SeedData.GetSeedMovies();
            await _moviesCollection.InsertManyAsync(seedMovies);

            _logger.LogInformation("Successfully seeded {Count} movies to the database.", seedMovies.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while seeding the database.");
            throw;
        }
    }
}
