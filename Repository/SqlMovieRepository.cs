using System.Data.SqlClient;
using Dapper;
using MovieProject.Dto;
using MovieProject.Model;
using MovieProject.Repository;


namespace MyMoviesApi.Repositories
{
	public class SqlMovieRepository : IMovieRepository
	{
		private readonly string _connectionString;

		public SqlMovieRepository(IConfiguration configuration)
		{
			_connectionString = configuration.GetConnectionString("DefaultConnection")
				?? throw new Exception("Connection string 'DefaultConnection' not found.");
		}

		public async Task AddMovieAsync(MovieDto movie)
		{
			await using var connection = new SqlConnection(_connectionString);
			await connection.OpenAsync();

			using var transaction = connection.BeginTransaction();

			try
			{
				// 1️⃣ جلب MovieTypeId بناءً على الاسم
				const string getTypeIdSql = @"
            SELECT MovieTypeId 
            FROM MovieType 
            WHERE Name = @MovieTypeName;";

				var movieTypeId = await connection.QuerySingleOrDefaultAsync<int>(
					getTypeIdSql, new { movie.MovieTypeName }, transaction); 

				if (movieTypeId == 0)
					throw new Exception($"نوع الفيلم '{movie.MovieTypeName}' غير موجود في قاعدة البيانات.");

				// 2️⃣ إدخال الفيلم
				const string insertMovieSql = @"
            INSERT INTO Movie (MovieTypeId, [Image], [Name], [Rate])
            VALUES (@MovieTypeId, @Image, @Name, @Rate);
            SELECT CAST(SCOPE_IDENTITY() as int);";

				var movieId = await connection.ExecuteScalarAsync<int>(insertMovieSql, new
				{
					MovieTypeId = movieTypeId,
					movie.Image,
					movie.Name,
					movie.Rate,
				}, transaction);

				// 3️⃣ إدخال أيام وأوقات العرض
				const string insertShowTimeSql = @"
            INSERT INTO MovieShowTime (MovieId, ShowDate, ShowTime)
            VALUES (@MovieId, @ShowDate, @ShowTime);";

				if (movie.ShowTimes != null && movie.ShowTimes.Any())
				{
					foreach (var showDay in movie.ShowTimes)
					{
						foreach (var time in showDay.Times)
						{
							await connection.ExecuteAsync(insertShowTimeSql, new
							{
								MovieId = movieId,
								ShowDate = showDay.Date,
								ShowTime = time
							}, transaction);
						}
					}
				}

				await transaction.CommitAsync();
			}
			catch
			{
				await transaction.RollbackAsync();
				throw;
			}
		}



		public async Task<IEnumerable<MovieDto>> GetAllMoviesAsync()
		{
			await using var connection = new SqlConnection(_connectionString);

			// 🧠 نربط Movie و MovieType و MovieShowTime
			const string sql = @"
        SELECT 
    m.MovieId,
    m.[Name],
    m.Rate,
    m.[Image],
    mt.Name AS MovieTypeName,
    st.ShowDate AS Date,
    st.ShowTime AS Time
FROM Movie m
INNER JOIN MovieType mt ON m.MovieTypeId = mt.MovieTypeId
LEFT JOIN MovieShowTime st ON m.MovieId = st.MovieId
ORDER BY m.MovieId, st.ShowDate, st.ShowTime;
";

			var movieDictionary = new Dictionary<int, MovieDto>();

			var result = await connection.QueryAsync<MovieDto, ShowTimeDto, MovieDto>(
				sql,
				(movie, showTime) =>
				{
					if (!movieDictionary.TryGetValue(movie.MovieId, out var movieEntry))
					{
						movieEntry = movie;
						movieEntry.ShowTimes = new List<ShowDayDto>();
						movieDictionary.Add(movie.MovieId, movieEntry);
					}

					if (showTime != null && showTime.Date != default)
					{
						// التحقق إن كان اليوم مضافًا مسبقًا
						var existingDay = movieEntry.ShowTimes.FirstOrDefault(x => x.Date == showTime.Date);

						if (existingDay == null)
						{
							existingDay = new ShowDayDto
							{
								Date = showTime.Date,
								Times = new List<TimeSpan>()
							};
							movieEntry.ShowTimes.Add(existingDay);
						}

						existingDay.Times.Add(showTime.Time);
					}

					return movieEntry;
				},
				splitOn: "Date"
			);

			return movieDictionary.Values;
		}

		public async Task<MovieDto?> GetByIdAsync(int id)
		{
			await using var connection = new SqlConnection(_connectionString);

			const string sql = @"
SELECT 
    m.MovieId,
    m.[Name],
    m.Rate,
    m.[Image],
    mt.Name AS MovieTypeName,
    st.ShowDate AS Date,
    st.ShowTime AS Time
FROM Movie m
INNER JOIN MovieType mt ON m.MovieTypeId = mt.MovieTypeId
LEFT JOIN MovieShowTime st ON m.MovieId = st.MovieId
WHERE m.MovieId = @id
ORDER BY st.ShowDate, st.ShowTime;";

			var movieDictionary = new Dictionary<int, MovieDto>();

			var result = await connection.QueryAsync<MovieDto, ShowTimeDto, MovieDto>(
				sql,
				(movie, showTime) =>
				{
					if (!movieDictionary.TryGetValue(movie.MovieId, out var movieEntry))
					{
						movieEntry = movie;
						movieEntry.ShowTimes = new List<ShowDayDto>();
						movieDictionary.Add(movie.MovieId, movieEntry);
					}

					if (showTime != null && showTime.Date != default)
					{
						var existingDay = movieEntry.ShowTimes.FirstOrDefault(x => x.Date == showTime.Date);
						if (existingDay == null)
						{
							existingDay = new ShowDayDto
							{
								Date = showTime.Date,
								Times = new List<TimeSpan>()
							};
							movieEntry.ShowTimes.Add(existingDay);
						}

						existingDay.Times.Add(showTime.Time);
					}

					return movieEntry;
				},
				new { id },
				splitOn: "Date"
			);

			return movieDictionary.Values.FirstOrDefault();
		}




		public async Task<IEnumerable<MovieDto>> GetByTypeNameAsync(string name)
		{
			await using var connection = new SqlConnection(_connectionString);

			const string sql = @"
SELECT 
    m.MovieId,
    m.[Name],
    m.Rate,
    m.[Image],
    mt.Name AS MovieTypeName,
    st.ShowDate AS Date,
    st.ShowTime AS Time
FROM Movie m
INNER JOIN MovieType mt ON m.MovieTypeId = mt.MovieTypeId
LEFT JOIN MovieShowTime st ON m.MovieId = st.MovieId
WHERE mt.Name = @name
ORDER BY m.MovieId, st.ShowDate, st.ShowTime;";

			var movieDictionary = new Dictionary<int, MovieDto>();

			var result = await connection.QueryAsync<MovieDto, ShowTimeDto, MovieDto>(
				sql,
				(movie, showTime) =>
				{
					if (!movieDictionary.TryGetValue(movie.MovieId, out var movieEntry))
					{
						movieEntry = movie;
						movieEntry.ShowTimes = new List<ShowDayDto>();
						movieDictionary.Add(movie.MovieId, movieEntry);
					}

					if (showTime != null && showTime.Date != default)
					{
						var existingDay = movieEntry.ShowTimes.FirstOrDefault(x => x.Date == showTime.Date);
						if (existingDay == null)
						{
							existingDay = new ShowDayDto
							{
								Date = showTime.Date,
								Times = new List<TimeSpan>()
							};
							movieEntry.ShowTimes.Add(existingDay);
						}

						existingDay.Times.Add(showTime.Time);
					}

					return movieEntry;
				},
				new { name },
				splitOn: "Date"
			);

			return movieDictionary.Values;
		}



		private string KeepOldIfEmpty(string newValue, string oldValue)
		{
			return string.IsNullOrWhiteSpace(newValue) ? oldValue : newValue;
		}

		private TimeSpan KeepOldIfEmpty(TimeSpan newValue, TimeSpan oldValue)
		{
			return newValue == TimeSpan.Zero ? oldValue : newValue;
		}

		public async Task<bool> UpdateMovieAsync(Movie2Dto newMovie)
		{
			await using var connection = new SqlConnection(_connectionString);
			await connection.OpenAsync();

			await using var transaction = await connection.BeginTransactionAsync();

			try
			{
				// 🔹 جلب بيانات الفيلم الحالية
				var existingMovie = await connection.QuerySingleOrDefaultAsync<Movie2Dto>(
					"SELECT * FROM [Movie] WHERE MovieId = @MovieId",
					new { newMovie.MovieId }, transaction);

				if (existingMovie == null)
					return false;

				// 🔹 تحديد MovieTypeId
				int? movieTypeId = null;
				if (!string.IsNullOrWhiteSpace(newMovie.MovieTypeName))
				{
					movieTypeId = await connection.QuerySingleOrDefaultAsync<int?>(
						"SELECT MovieTypeId FROM [MovieType] WHERE Name = @MovieTypeName",
						new { newMovie.MovieTypeName }, transaction);
				}

				if (movieTypeId == null)
				{
					movieTypeId = await connection.QuerySingleOrDefaultAsync<int?>(
						"SELECT MovieTypeId FROM [Movie] WHERE MovieId = @MovieId",
						new { newMovie.MovieId }, transaction);
				}

				// 🔹 الاحتفاظ بالقيم القديمة إذا كانت الجديدة فارغة
				newMovie.Name = KeepOldIfEmpty(newMovie.Name, existingMovie.Name);
				newMovie.Rate = KeepOldIfEmpty(newMovie.Rate, existingMovie.Rate);
				newMovie.Image = string.IsNullOrWhiteSpace(newMovie.Image) ? existingMovie.Image : newMovie.Image;
				

				// 🔹 تحديث بيانات الفيلم
				const string updateMovieQuery = @"
UPDATE [Movie]
SET Name = @Name,
    Image = @Image,
    Rate = @Rate,
    MovieTypeId = @MovieTypeId
WHERE MovieId = @MovieId;";

				var parameters = new
				{
					newMovie.MovieId,
					newMovie.Name,
					newMovie.Image,
					newMovie.Rate,
					
					MovieTypeId = movieTypeId
				};

				int movieRows = await connection.ExecuteAsync(updateMovieQuery, parameters, transaction);

				// 🔹 تحديث أوقات العرض (إن وُجدت)
				if (newMovie.ShowTimes != null && newMovie.ShowTimes.Any())
				{
					// حذف أوقات العرض القديمة للفيلم
					const string deleteOldTimes = "DELETE FROM [MovieShowTime] WHERE MovieId = @MovieId;";
					await connection.ExecuteAsync(deleteOldTimes, new { newMovie.MovieId }, transaction);

					// إدخال الأوقات الجديدة
					const string insertNewTime = @"
INSERT INTO [MovieShowTime] (MovieId, ShowDate, ShowTime)
VALUES (@MovieId, @ShowDate, @ShowTime);";

					foreach (var showDay in newMovie.ShowTimes)
					{
						foreach (var time in showDay.Times)
						{
							await connection.ExecuteAsync(insertNewTime, new
							{
								newMovie.MovieId,
								ShowDate = showDay.Date,
								ShowTime = time
							}, transaction);
						}
					}
				}

				await transaction.CommitAsync();
				return movieRows > 0;
			}
			catch
			{
				await transaction.RollbackAsync();
				throw;
			}
		}


		public async Task<bool> DeleteMovieAsync(int movieId)
		{
			await using var connection = new SqlConnection(_connectionString);

			try
			{
				const string sql = "DELETE FROM [Movie] WHERE MovieId = @MovieId";

				var affectedRows = await connection.ExecuteAsync(sql, new { MovieId = movieId });

				return affectedRows > 0;
			}
			catch (Exception ex)
			{
				
				throw new Exception($"Error deleting movie: {ex.Message}", ex);
			}
		}
	}
}
