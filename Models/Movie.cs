using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MovieApi.Models;

/// <summary>
/// Represents a movie in the database with validation attributes
/// </summary>
public class Movie
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [Required(ErrorMessage = "Title is required")]
    [StringLength(200, MinimumLength = 1, ErrorMessage = "Title must be between 1 and 200 characters")]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Director is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Director name must be between 2 and 100 characters")]
    public string Director { get; set; } = string.Empty;

    [Required(ErrorMessage = "Release year is required")]
    [Range(1888, 2100, ErrorMessage = "Release year must be between 1888 and 2100")]
    public int ReleaseYear { get; set; }

    [Required(ErrorMessage = "Genre is required")]
    [MinLength(1, ErrorMessage = "At least one genre is required")]
    public List<string> Genres { get; set; } = new();

    [Range(0, 10, ErrorMessage = "Rating must be between 0 and 10")]
    public double Rating { get; set; }

    [Range(1, 600, ErrorMessage = "Duration must be between 1 and 600 minutes")]
    public int DurationMinutes { get; set; }

    public List<string> Actors { get; set; } = new();

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}
