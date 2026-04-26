using Dapper;
using MovieProject.Dto;
using System.Data.SqlClient;

namespace MovieProject.Repository
{
	public class SqlVendorRepository : IVendorRepository
	{
		private readonly string _connectionString;

		public SqlVendorRepository(IConfiguration configuration)
		{
			_connectionString = configuration.GetConnectionString("DefaultConnection")
				?? throw new Exception("Connection string 'DefaultConnection' not found.");
		}

		// 🧩 إدخال User و Vendor معًا
		public async Task<int> AddVendorWithUserAsync(VendorRegistrationRequestDto request)
		{
			await using var connection = new SqlConnection(_connectionString);
			await connection.OpenAsync();

			using var transaction = connection.BeginTransaction();

			try
			{
				// ✅ تشفير كلمة المرور باستخدام BCrypt
				string hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.Password, workFactor: 11);

				// 1️⃣ إدخال المستخدم في جدول [user]
				const string insertUserSql = @"
                INSERT INTO [user] (UserTypeId, fullName, email, [password], phoneNumber)
                OUTPUT INSERTED.UserId
                VALUES (@UserTypeId, @FullName, @Email, @Password, @PhoneNumber);";

				var userParams = new
				{
					request.UserTypeId,
					request.FullName,
					request.Email,
					Password = hashedPassword, // ✅ تخزين الكلمة المشفّرة
					request.PhoneNumber
				};

				int userId = await connection.ExecuteScalarAsync<int>(
					insertUserSql, userParams, transaction: transaction);

				// 2️⃣ إدخال البائع في جدول [Vendor]
				const string insertVendorSql = @"
                INSERT INTO [Vendor] (UserId, Position, CreatedAt)
                OUTPUT INSERTED.VendorId
                VALUES (@UserId, @Position, @CreatedAt);";

				var vendorParams = new
				{
					UserId = userId,
					request.Position,
					CreatedAt = DateTime.UtcNow
				};

				int vendorId = await connection.ExecuteScalarAsync<int>(
					insertVendorSql, vendorParams, transaction: transaction);

				// 3️⃣ تأكيد العملية
				transaction.Commit();

				return vendorId;
			}
			catch
			{
				// في حال فشل أي خطوة → إلغاء كل العملية
				transaction.Rollback();
				throw;
			}
		}
		public async Task<bool> DeleteVendorAsync(int vendorId)
		{
			await using var connection = new SqlConnection(_connectionString);
			await connection.OpenAsync();

			using var transaction = connection.BeginTransaction();

			try
			{
				// 1️⃣ الحصول على الـ UserId المرتبط بالبائع قبل الحذف
				const string getUserIdSql = @"SELECT UserId FROM [Vendor] WHERE VendorId = @VendorId;";
				int? userId = await connection.ExecuteScalarAsync<int?>(getUserIdSql, new { VendorId = vendorId }, transaction);

				if (userId == null)
					return false; // لم يتم العثور على البائع المطلوب

				// 2️⃣ حذف البائع من جدول Vendor
				const string deleteVendorSql = @"DELETE FROM [Vendor] WHERE VendorId = @VendorId;";
				await connection.ExecuteAsync(deleteVendorSql, new { VendorId = vendorId }, transaction);

				// 3️⃣ حذف المستخدم المرتبط من جدول [user]
				const string deleteUserSql = @"DELETE FROM [user] WHERE UserId = @UserId;";
				await connection.ExecuteAsync(deleteUserSql, new { UserId = userId }, transaction);

				// 4️⃣ تأكيد العملية
				transaction.Commit();

				return true;
			}
			catch
			{
				transaction.Rollback();
				throw; // ترمي الخطأ للـ controller للتعامل معه
			}
		}

		public async Task<IEnumerable<VendorDetailsDto>> GetAllVendorsWithUserAsync()
		{
			await using var connection = new SqlConnection(_connectionString);

			const string sql = @"
                SELECT 
                    v.VendorId,
                    v.Position,
                    v.CreatedAt,
                    u.FullName,
                    u.Email,
                    u.PhoneNumber
                FROM [Vendor] v
                INNER JOIN [User] u ON v.UserId = u.UserId;";

			return await connection.QueryAsync<VendorDetailsDto>(sql);
		}

	}
}
