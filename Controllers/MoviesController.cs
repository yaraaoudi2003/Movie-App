using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieProject.Dto;
using MovieProject.Model;
using MovieProject.Repository;


namespace MyMoviesApi.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	//[Authorize(Roles = "Admin")]
	public class MoviesController : ControllerBase
	{
		private readonly IMovieRepository _repository;

		public MoviesController(IMovieRepository repository)
		{
			_repository = repository;
		}

		// ✅ GET: api/movies
		[HttpGet]
		public async Task<ActionResult<IEnumerable<MovieDto>>> GetAllMovies()
		{
			var movies = await _repository.GetAllMoviesAsync();
			return Ok(movies);
		}

		// ✅ GET: api/movies/{id}
		[HttpGet("{id:int}")]
		public async Task<ActionResult<MovieDto>> GetById(int id)
		{
			var movie = await _repository.GetByIdAsync(id);
			if (movie == null)
				return NotFound($"🎬 لا يوجد فيلم بالمعرّف {id}");
			return Ok(movie);
		}

		// ✅ GET: api/movies/type/{typeName}
		[HttpGet("type/{typeName}")]
		public async Task<ActionResult<IEnumerable<MovieDto>>> GetByTypeName(string typeName)
		{
			var movies = await _repository.GetByTypeNameAsync(typeName);
			if (movies == null)
				return NotFound($"🚫 لا توجد أفلام من نوع {typeName}");
			return Ok(movies);
		}

		// ✅ POST: api/movies
		[HttpPost]
		public async Task<ActionResult> AddMovie([FromBody] MovieDto movie)
		{
			if (movie == null)
				return BadRequest("❌ بيانات الفيلم غير صحيحة");

			try
			{
				await _repository.AddMovieAsync(movie);
				return Ok("✅ تم إضافة الفيلم بنجاح");
			}
			catch (Exception ex)
			{
				return BadRequest($"⚠️ حدث خطأ أثناء إضافة الفيلم: {ex.Message}");
			}
		}

		// ✅ PUT: api/movies/{id}
		[HttpPut("{id:int}")]
		public async Task<ActionResult> UpdateMovie(int id, [FromBody] Movie2Dto movie)
		{
			if (movie == null || movie.MovieId != id)
				return BadRequest("❌ بيانات التحديث غير متطابقة مع المعرف");

			try
			{
				var updated = await _repository.UpdateMovieAsync(movie);
				if (!updated)
					return NotFound($"🎞️ لا يوجد فيلم بالمعرّف {id}");
				return Ok("✅ تم تحديث الفيلم بنجاح");
			}
			catch (Exception ex)
			{
				return BadRequest($"⚠️ خطأ أثناء التحديث: {ex.Message}");
			}
		}

		// ✅ DELETE: api/movies/{id}
		[HttpDelete("{id:int}")]
		public async Task<ActionResult> DeleteMovie(int id)
		{
			try
			{
				var deleted = await _repository.DeleteMovieAsync(id);
				if (!deleted)
					return NotFound($"🚫 لا يوجد فيلم بالمعرّف {id}");
				return Ok("🗑️ تم حذف الفيلم بنجاح");
			}
			catch (Exception ex)
			{
				return BadRequest($"⚠️ خطأ أثناء الحذف: {ex.Message}");
			}
		}
	}
}