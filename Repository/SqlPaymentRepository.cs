using Dapper;
using MovieProject.Model;
using MovieProject.Repository;
using System.Data;

public class SqlPaymentRepository : IPaymentRepository
{
	private readonly IDbConnection _db;

	public SqlPaymentRepository(IDbConnection db)
	{
		_db = db;
	}

	public async Task<int> CreateAsync(Payment payment)
	{
		var sql = @"
        INSERT INTO Payment (ReservationId, Amount, PaymentMethod, PaymentStatus)
        VALUES (@ReservationId, @Amount, @PaymentMethod, @PaymentStatus);
        SELECT CAST(SCOPE_IDENTITY() AS INT);";

		return await _db.QuerySingleAsync<int>(sql, payment);
	}

	public async Task UpdateStatusByReservationIdAsync(int reservationId, string status)
	{
		var sql = @"
        UPDATE Payment
        SET PaymentStatus = @Status
        WHERE ReservationId = @ReservationId";

		await _db.ExecuteAsync(sql, new { Status = status, ReservationId = reservationId });
	}
}
