using Dapper;
using MovieProject.Dto;
using MovieProject.Model;
using System.Data.SqlClient;


namespace MovieProject.Repository
{
	public class SqlSnackRepository : ISnackRepository
	{
		private readonly string _connectionString;

		public SqlSnackRepository(IConfiguration configuration)
		{
			_connectionString = configuration.GetConnectionString("DefaultConnection")
				?? throw new Exception("Connection string 'DefaultConnection' not found.");
		}

		public async Task<int> AddSnackAsync(Snack snack)
		{
			await using var connection = new SqlConnection(_connectionString);
			
				const string sql = @"
                INSERT INTO [Snack] ([Type], [Name], Price, [Image])
                OUTPUT INSERTED.SnackId
                VALUES (@Type, @Name, @Price, @Image);";

				var insertedId = await connection.ExecuteScalarAsync<int>(sql, snack);
				snack.SnackId = insertedId;
				return insertedId;
			
		}

		public async Task<IEnumerable<Snack>> GetAllAsync()
		{
			await using var connection = new SqlConnection(_connectionString);

			const string sql = @"SELECT SnackId, [Type], [Name], Price, [Image] FROM [Snack]";
			return await connection.QueryAsync<Snack>(sql);
		}

		public async Task<Snack?> GetByIdAsync(int id)
		{
			await using var connection = new SqlConnection(_connectionString);

			const string sql = @"SELECT SnackId, [Type], [Name], Price, [Image] 
                                 FROM [Snack] WHERE SnackId = @id";

			return await connection.QuerySingleOrDefaultAsync<Snack>(sql, new { id });
		}
		/*	public async Task<bool> UpdateSnackAsync(Snack snack)
			{
				await using var connection = new SqlConnection(_connectionString);

				const string sql = @"
					UPDATE [Snack]
					SET [Type] = @Type,
						[Name] = @Name,
						Price = @Price,
						[Image] = @Image
					WHERE SnackId = @SnackId;";

				var rowsAffected = await connection.ExecuteAsync(sql, snack);
				return rowsAffected > 0;
			}*/
		private string KeepOldIfEmpty(string newValue, string oldValue)
		{
			return string.IsNullOrWhiteSpace(newValue) ? oldValue : newValue;
		}
		public async Task<bool> UpdateRestaurantUserAsync( Snack newSnack)
		{
			using (var connection = new SqlConnection(_connectionString))
			{
				await connection.OpenAsync();

				using (var transaction = connection.BeginTransaction())
				{
					try
					{

						var existingSnack = await connection.QuerySingleOrDefaultAsync<Snack>(
							"SELECT * FROM [Snack] WHERE SnackId = @SnackId",
							new { SnackId = newSnack.SnackId }, transaction);

						if (existingSnack == null )
							return false;


						newSnack.Name = KeepOldIfEmpty(newSnack.Name, existingSnack.Name);
						newSnack.Type = KeepOldIfEmpty(newSnack.Type, existingSnack.Type);
						newSnack.Image = KeepOldIfEmpty(newSnack.Image, existingSnack.Image);
						newSnack.Price = KeepOldIfEmpty(newSnack.Price, existingSnack.Price);

						string updateSnackQuery = @"UPDATE [Snack] SET 
						name = @name, 
						type = @type, 
						Image = @Image, 
						Price = @Price
					WHERE SnackId = @SnackId";

						int SnackRows = await connection.ExecuteAsync(updateSnackQuery, newSnack, transaction);
						transaction.Commit();
						return SnackRows > 0 ;
					}
					catch
					{
						transaction.Rollback();
						throw;

					}
				}
			}
		}


		// ✅ حذف سناك
		public async Task<bool> DeleteSnackAsync(int id)
		{
			await using var connection = new SqlConnection(_connectionString);

			const string sql = @"DELETE FROM [Snack] WHERE SnackId = @id;";

			var rowsAffected = await connection.ExecuteAsync(sql, new { id });
			return rowsAffected > 0;
		}

		public async Task<Snack?> GetByNameAsync(string name)
		{
			await using var connection = new SqlConnection(_connectionString);
			const string sql = @"SELECT TOP 1 * FROM [Snack] WHERE [name] = @name";
			return await connection.QuerySingleOrDefaultAsync<Snack>(sql, new { name });
		}

	}
}
