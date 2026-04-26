using Dapper;
using MovieProject.Dto;
using System.Data.SqlClient;

namespace MovieProject.Repository
{
	public class ProfileRepository : IProfileRepository

	{
		private readonly string _connectionString;

		public ProfileRepository(string connectionString)
		{
			_connectionString = connectionString;
		}

		public async Task<ProfileDto> GetProfileAsync(int userId)
		{
			using (var connection = new SqlConnection(_connectionString))
			{
				await connection.OpenAsync();

				string query = @"
                SELECT 
                    u.UserId,
                    u.FullName,
                    u.Email,
                    u.PhoneNumber,
                    u.ProfileImage as ProfileImageUrl,
                    u.Address,
                    u.DateOfBirth,
                    u.Gender,
                    u.CreatedDate,
                    ut.Name as UserType
                FROM 
                    [user] u
                INNER JOIN 
                    UserType ut ON u.UserTypeId = ut.UserTypeId
                WHERE 
                    u.UserId = @UserId";

				return await connection.QueryFirstOrDefaultAsync<ProfileDto>(query, new { UserId = userId });
			}
		}
		public async Task<ProfileDto> GetUserProfileByAdminAsync(int userId)
		{
			await using var connection = new SqlConnection(_connectionString);
			await connection.OpenAsync();

			const string query = @"
        SELECT 
            u.UserId,
            u.FullName,
            u.Email,
            u.PhoneNumber,
            u.ProfileImage AS ProfileImageUrl,
            u.Address,
            u.DateOfBirth,
            u.Gender,
            u.CreatedDate,
            ut.Name AS UserType
        FROM 
            [user] u
        INNER JOIN 
            UserType ut ON u.UserTypeId = ut.UserTypeId
        WHERE 
            u.UserId = @UserId";

			var profile = await connection.QueryFirstOrDefaultAsync<ProfileDto>(query, new { UserId = userId });

			if (profile == null)
				throw new Exception($"لم يتم العثور على مستخدم بالرقم: {userId}");

			return profile;
		}


		public async Task<bool> UpdateProfileAsync(int userId, UpdateProfileDto updateDto)
		{
			using (var connection = new SqlConnection(_connectionString))
			{
				await connection.OpenAsync();

				string query = @"
                UPDATE [user] 
                SET 
                    FullName = @FullName,
                    PhoneNumber = @PhoneNumber,
                    Address = @Address,
                    DateOfBirth = @DateOfBirth,
                    Gender = @Gender,
                    LastUpdated = GETDATE()
                WHERE 
                    UserId = @UserId";

				var parameters = new
				{
					updateDto.FullName,
					updateDto.PhoneNumber,
					updateDto.Address,
					updateDto.DateOfBirth,
					updateDto.Gender,
					UserId = userId
				};

				var affectedRows = await connection.ExecuteAsync(query, parameters);
				return affectedRows > 0;
			}
		}

		public async Task<bool> ChangePasswordAsync(int userId, ChangePasswordDto changePasswordDto)
		{
			using (var connection = new SqlConnection(_connectionString))
			{
				await connection.OpenAsync();

				// أولاً: التحقق من كلمة المرور الحالية
				string verifyQuery = "SELECT Password FROM [user] WHERE UserId = @UserId";
				string currentHashedPassword = await connection.ExecuteScalarAsync<string>(verifyQuery, new { UserId = userId });

				if (!BCrypt.Net.BCrypt.Verify(changePasswordDto.CurrentPassword, currentHashedPassword))
				{
					return false;
				}

				// ثانياً: تحديث كلمة المرور
				string newHashedPassword = BCrypt.Net.BCrypt.HashPassword(changePasswordDto.NewPassword);

				string updateQuery = @"
                UPDATE [user] 
                SET 
                    Password = @NewPassword,
                    LastUpdated = GETDATE()
                WHERE 
                    UserId = @UserId";

				var parameters = new
				{
					NewPassword = newHashedPassword,
					UserId = userId
				};

				var affectedRows = await connection.ExecuteAsync(updateQuery, parameters);
				return affectedRows > 0;
			}
		}

		public async Task<bool> UpdateProfileImageAsync(int userId, string imagePath)
		{
			using (var connection = new SqlConnection(_connectionString))
			{
				await connection.OpenAsync();

				string query = @"
                UPDATE [user] 
                SET 
                    ProfileImage = @ProfileImage,
                    LastUpdated = GETDATE()
                WHERE 
                    UserId = @UserId";

				var affectedRows = await connection.ExecuteAsync(query, new
				{
					ProfileImage = imagePath,
					UserId = userId
				});

				return affectedRows > 0;
			}
		}

		public async Task<bool> DeleteProfileImageAsync(int userId)
		{
			using (var connection = new SqlConnection(_connectionString))
			{
				await connection.OpenAsync();

				string query = @"
                UPDATE [user] 
                SET 
                    ProfileImage = NULL,
                    LastUpdated = GETDATE()
                WHERE 
                    UserId = @UserId";

				var affectedRows = await connection.ExecuteAsync(query, new { UserId = userId });
				return affectedRows > 0;
			}
		}
	}
}
