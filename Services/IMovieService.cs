using MovieApi.Common;
using MovieApi.Models;

namespace MovieApi.Services;

/// <summary>
/// Interface for movie service operations
/// </summary>
public interface IMovieService
{
    Task<Result<List<Movie>>> GetAllAsync();
    Task<Result<Movie>> GetByIdAsync(string id);
    Task<Result<Movie>> CreateAsync(Movie movie);
    Task<Result<Movie>> UpdateAsync(string id, Movie movie);
    Task<Result> DeleteAsync(string id);
    Task<Result<List<Movie>>> SearchByTitleAsync(string title);
    Task<Result<List<Movie>>> GetByGenreAsync(string genre);
}
