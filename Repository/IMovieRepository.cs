using MovieProject.Dto;
using MovieProject.Model;

namespace MovieProject.Repository
{
	public interface IMovieRepository
	{
		Task AddMovieAsync(MovieDto movie);
		Task<IEnumerable<MovieDto>> GetAllMoviesAsync();
	    Task<MovieDto?> GetByIdAsync(int id);
		Task<IEnumerable<MovieDto>> GetByTypeNameAsync(string name);
		Task<bool> UpdateMovieAsync(Movie2Dto newMovie);
		Task<bool> DeleteMovieAsync(int movieId);
	}
}
