using MovieProject.Model;

namespace MovieProject.Repository
{
	public interface IPaymentRepository
	{
		Task<int> CreateAsync(Payment payment);
		Task UpdateStatusByReservationIdAsync(int reservationId, string status);
	}
}
