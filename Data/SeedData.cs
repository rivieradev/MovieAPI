using MovieApi.Models;

namespace MovieApi.Data;

/// <summary>
/// Provides sample data for seeding the database
/// </summary>
public static class SeedData
{
    public static List<Movie> GetSeedMovies()
    {
        return new List<Movie>
        {
            new Movie
            {
                Title = "The Shawshank Redemption",
                Description = "Two imprisoned men bond over a number of years, finding solace and eventual redemption through acts of common decency.",
                Director = "Frank Darabont",
                ReleaseYear = 1994,
                Genres = new List<string> { "Drama" },
                Rating = 9.3,
                DurationMinutes = 142,
                Actors = new List<string> { "Tim Robbins", "Morgan Freeman", "Bob Gunton" },
                CreatedAt = DateTime.UtcNow
            },
            new Movie
            {
                Title = "The Godfather",
                Description = "The aging patriarch of an organized crime dynasty transfers control of his clandestine empire to his reluctant son.",
                Director = "Francis Ford Coppola",
                ReleaseYear = 1972,
                Genres = new List<string> { "Crime", "Drama" },
                Rating = 9.2,
                DurationMinutes = 175,
                Actors = new List<string> { "Marlon Brando", "Al Pacino", "James Caan" },
                CreatedAt = DateTime.UtcNow
            },
            new Movie
            {
                Title = "The Dark Knight",
                Description = "When the menace known as the Joker wreaks havoc and chaos on the people of Gotham, Batman must accept one of the greatest psychological and physical tests.",
                Director = "Christopher Nolan",
                ReleaseYear = 2008,
                Genres = new List<string> { "Action", "Crime", "Drama" },
                Rating = 9.0,
                DurationMinutes = 152,
                Actors = new List<string> { "Christian Bale", "Heath Ledger", "Aaron Eckhart" },
                CreatedAt = DateTime.UtcNow
            },
            new Movie
            {
                Title = "Pulp Fiction",
                Description = "The lives of two mob hitmen, a boxer, a gangster and his wife intertwine in four tales of violence and redemption.",
                Director = "Quentin Tarantino",
                ReleaseYear = 1994,
                Genres = new List<string> { "Crime", "Drama" },
                Rating = 8.9,
                DurationMinutes = 154,
                Actors = new List<string> { "John Travolta", "Uma Thurman", "Samuel L. Jackson" },
                CreatedAt = DateTime.UtcNow
            },
            new Movie
            {
                Title = "Inception",
                Description = "A thief who steals corporate secrets through the use of dream-sharing technology is given the inverse task of planting an idea.",
                Director = "Christopher Nolan",
                ReleaseYear = 2010,
                Genres = new List<string> { "Action", "Sci-Fi", "Thriller" },
                Rating = 8.8,
                DurationMinutes = 148,
                Actors = new List<string> { "Leonardo DiCaprio", "Joseph Gordon-Levitt", "Elliot Page" },
                CreatedAt = DateTime.UtcNow
            },
            new Movie
            {
                Title = "Forrest Gump",
                Description = "The presidencies of Kennedy and Johnson, the Vietnam War, and other historical events unfold from the perspective of an Alabama man.",
                Director = "Robert Zemeckis",
                ReleaseYear = 1994,
                Genres = new List<string> { "Drama", "Romance" },
                Rating = 8.8,
                DurationMinutes = 142,
                Actors = new List<string> { "Tom Hanks", "Robin Wright", "Gary Sinise" },
                CreatedAt = DateTime.UtcNow
            },
            new Movie
            {
                Title = "The Matrix",
                Description = "A computer hacker learns from mysterious rebels about the true nature of his reality and his role in the war against its controllers.",
                Director = "Lana Wachowski",
                ReleaseYear = 1999,
                Genres = new List<string> { "Action", "Sci-Fi" },
                Rating = 8.7,
                DurationMinutes = 136,
                Actors = new List<string> { "Keanu Reeves", "Laurence Fishburne", "Carrie-Anne Moss" },
                CreatedAt = DateTime.UtcNow
            },
            new Movie
            {
                Title = "Goodfellas",
                Description = "The story of Henry Hill and his life in the mob, covering his relationship with his wife and his partners in crime.",
                Director = "Martin Scorsese",
                ReleaseYear = 1990,
                Genres = new List<string> { "Crime", "Drama" },
                Rating = 8.7,
                DurationMinutes = 146,
                Actors = new List<string> { "Robert De Niro", "Ray Liotta", "Joe Pesci" },
                CreatedAt = DateTime.UtcNow
            },
            new Movie
            {
                Title = "Interstellar",
                Description = "A team of explorers travel through a wormhole in space in an attempt to ensure humanity's survival.",
                Director = "Christopher Nolan",
                ReleaseYear = 2014,
                Genres = new List<string> { "Adventure", "Drama", "Sci-Fi" },
                Rating = 8.6,
                DurationMinutes = 169,
                Actors = new List<string> { "Matthew McConaughey", "Anne Hathaway", "Jessica Chastain" },
                CreatedAt = DateTime.UtcNow
            },
            new Movie
            {
                Title = "Parasite",
                Description = "Greed and class discrimination threaten the newly formed symbiotic relationship between the wealthy Park family and the destitute Kim clan.",
                Director = "Bong Joon Ho",
                ReleaseYear = 2019,
                Genres = new List<string> { "Drama", "Thriller" },
                Rating = 8.5,
                DurationMinutes = 132,
                Actors = new List<string> { "Song Kang-ho", "Lee Sun-kyun", "Cho Yeo-jeong" },
                CreatedAt = DateTime.UtcNow
            },
            new Movie
            {
                Title = "The Lion King",
                Description = "Lion prince Simba and his father are targeted by his bitter uncle, who wants to ascend the throne himself.",
                Director = "Roger Allers",
                ReleaseYear = 1994,
                Genres = new List<string> { "Animation", "Adventure", "Drama" },
                Rating = 8.5,
                DurationMinutes = 88,
                Actors = new List<string> { "Matthew Broderick", "Jeremy Irons", "James Earl Jones" },
                CreatedAt = DateTime.UtcNow
            },
            new Movie
            {
                Title = "Gladiator",
                Description = "A former Roman General sets out to exact vengeance against the corrupt emperor who murdered his family and sent him into slavery.",
                Director = "Ridley Scott",
                ReleaseYear = 2000,
                Genres = new List<string> { "Action", "Adventure", "Drama" },
                Rating = 8.5,
                DurationMinutes = 155,
                Actors = new List<string> { "Russell Crowe", "Joaquin Phoenix", "Connie Nielsen" },
                CreatedAt = DateTime.UtcNow
            }
        };
    }
}
