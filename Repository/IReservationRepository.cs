using MovieProject.Model;

namespace MovieProject.Repository
{
	public interface IReservationRepository
	{
		Task<int> CreateAsync(Reservation reservation);
		Task<Reservation> GetByIdAsync(int reservationId);
	}
}
