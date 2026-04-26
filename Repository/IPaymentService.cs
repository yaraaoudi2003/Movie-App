using MovieProject.Model;

namespace MovieProject.Repository
{
	public interface IPaymentService
	{
		Task<string> CreatePaymentIntentAsync(int reservationId, decimal amount);
	}
}
