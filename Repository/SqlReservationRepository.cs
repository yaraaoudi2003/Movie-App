using Dapper;
using MovieProject.Model;
using MovieProject.Repository;
using System.Data;

public class SqlReservationRepository : IReservationRepository
{
	private readonly IDbConnection _db;

	public SqlReservationRepository(IDbConnection db)
	{
		_db = db;
	}

	public async Task<int> CreateAsync(Reservation reservation)
	{
		var sql = @"
        INSERT INTO Reservation (UserId, TicketType, NumberOfTickets, SnackType, SnackPrice, Total)
        VALUES (@UserId, @TicketType, @NumberOfTickets, @SnackType, @SnackPrice, @Total);
        SELECT CAST(SCOPE_IDENTITY() AS INT);";

		return await _db.QuerySingleAsync<int>(sql, reservation);
	}

	public async Task<Reservation> GetByIdAsync(int reservationId)
	{
		return await _db.QuerySingleAsync<Reservation>(
			"SELECT * FROM Reservation WHERE ReservationId = @Id",
			new { Id = reservationId });
	}
}
