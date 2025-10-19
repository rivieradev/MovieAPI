using Microsoft.AspNetCore.Mvc;
using MovieApi.Models;
using MovieApi.Services;

namespace MovieApi.Controllers;

/// <summary>
/// Controller for managing movies
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class MoviesController : ControllerBase
{
    private readonly IMovieService _movieService;
    private readonly ILogger<MoviesController> _logger;

    public MoviesController(IMovieService movieService, ILogger<MoviesController> logger)
    {
        _movieService = movieService;
        _logger = logger;
    }

    /// <summary>
    /// Get all movies
    /// </summary>
    /// <returns>List of all movies</returns>
    /// <response code="200">Returns the list of movies</response>
    /// <response code="500">If there was an internal server error</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll()
    {
        _logger.LogInformation("Getting all movies");

        var result = await _movieService.GetAllAsync();

        if (!result.IsSuccess)
        {
            _logger.LogError("Failed to retrieve movies: {Error}", result.Error);
            return StatusCode(StatusCodes.Status500InternalServerError, new { errors = result.GetAllErrors() });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Get a specific movie by ID
    /// </summary>
    /// <param name="id">The movie ID</param>
    /// <returns>The movie with the specified ID</returns>
    /// <response code="200">Returns the movie</response>
    /// <response code="404">If the movie is not found</response>
    /// <response code="500">If there was an internal server error</response>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetById(string id)
    {
        _logger.LogInformation("Getting movie with ID: {MovieId}", id);

        var result = await _movieService.GetByIdAsync(id);

        if (!result.IsSuccess)
        {
            _logger.LogWarning("Movie not found with ID: {MovieId}", id);
            return NotFound(new { errors = result.GetAllErrors() });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Create a new movie
    /// </summary>
    /// <param name="movie">The movie to create</param>
    /// <returns>The created movie</returns>
    /// <response code="201">Returns the newly created movie</response>
    /// <response code="400">If the movie data is invalid</response>
    /// <response code="500">If there was an internal server error</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create([FromBody] Movie movie)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            return BadRequest(new { errors });
        }

        _logger.LogInformation("Creating new movie: {MovieTitle}", movie.Title);

        var result = await _movieService.CreateAsync(movie);

        if (!result.IsSuccess)
        {
            _logger.LogError("Failed to create movie: {Error}", result.Error);
            return BadRequest(new { errors = result.GetAllErrors() });
        }

        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
    }

    /// <summary>
    /// Update an existing movie
    /// </summary>
    /// <param name="id">The movie ID</param>
    /// <param name="movie">The updated movie data</param>
    /// <returns>The updated movie</returns>
    /// <response code="200">Returns the updated movie</response>
    /// <response code="400">If the movie data is invalid</response>
    /// <response code="404">If the movie is not found</response>
    /// <response code="500">If there was an internal server error</response>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Update(string id, [FromBody] Movie movie)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            return BadRequest(new { errors });
        }

        _logger.LogInformation("Updating movie with ID: {MovieId}", id);

        var result = await _movieService.UpdateAsync(id, movie);

        if (!result.IsSuccess)
        {
            if (result.Error?.Contains("not found") == true)
            {
                _logger.LogWarning("Movie not found with ID: {MovieId}", id);
                return NotFound(new { errors = result.GetAllErrors() });
            }

            _logger.LogError("Failed to update movie: {Error}", result.Error);
            return BadRequest(new { errors = result.GetAllErrors() });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Delete a movie
    /// </summary>
    /// <param name="id">The movie ID</param>
    /// <returns>No content</returns>
    /// <response code="204">If the movie was successfully deleted</response>
    /// <response code="404">If the movie is not found</response>
    /// <response code="500">If there was an internal server error</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete(string id)
    {
        _logger.LogInformation("Deleting movie with ID: {MovieId}", id);

        var result = await _movieService.DeleteAsync(id);

        if (!result.IsSuccess)
        {
            _logger.LogWarning("Failed to delete movie with ID: {MovieId}", id);
            return NotFound(new { errors = result.GetAllErrors() });
        }

        return NoContent();
    }

    /// <summary>
    /// Search movies by title
    /// </summary>
    /// <param name="title">The search term for the title</param>
    /// <returns>List of movies matching the search criteria</returns>
    /// <response code="200">Returns the list of matching movies</response>
    /// <response code="400">If the search term is invalid</response>
    /// <response code="500">If there was an internal server error</response>
    [HttpGet("search")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SearchByTitle([FromQuery] string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            return BadRequest(new { errors = new[] { "Search title cannot be empty" } });
        }

        _logger.LogInformation("Searching movies with title: {Title}", title);

        var result = await _movieService.SearchByTitleAsync(title);

        if (!result.IsSuccess)
        {
            _logger.LogError("Failed to search movies: {Error}", result.Error);
            return StatusCode(StatusCodes.Status500InternalServerError, new { errors = result.GetAllErrors() });
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Get movies by genre
    /// </summary>
    /// <param name="genre">The genre to filter by</param>
    /// <returns>List of movies in the specified genre</returns>
    /// <response code="200">Returns the list of movies in the genre</response>
    /// <response code="400">If the genre is invalid</response>
    /// <response code="500">If there was an internal server error</response>
    [HttpGet("genre/{genre}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetByGenre(string genre)
    {
        if (string.IsNullOrWhiteSpace(genre))
        {
            return BadRequest(new { errors = new[] { "Genre cannot be empty" } });
        }

        _logger.LogInformation("Getting movies with genre: {Genre}", genre);

        var result = await _movieService.GetByGenreAsync(genre);

        if (!result.IsSuccess)
        {
            _logger.LogError("Failed to retrieve movies by genre: {Error}", result.Error);
            return StatusCode(StatusCodes.Status500InternalServerError, new { errors = result.GetAllErrors() });
        }

        return Ok(result.Value);
    }
}
