using Microsoft.AspNetCore.Mvc;
using MovieProject.Model;
using MovieProject.Repository;

[ApiController]
[Route("api/reservations")]
public class ReservationController : ControllerBase
{
	private readonly IReservationRepository _reservationRepo;
	private readonly IPaymentRepository _paymentRepo;
	private readonly IPaymentService _paymentService;

	public ReservationController(
		IReservationRepository reservationRepo,
		IPaymentRepository paymentRepo,
		IPaymentService paymentService)
	{
		_reservationRepo = reservationRepo;
		_paymentRepo = paymentRepo;
		_paymentService = paymentService;
	}

	[HttpPost]
	public async Task<IActionResult> CreateReservation(Reservation reservation)
	{
		var reservationId = await _reservationRepo.CreateAsync(reservation);

		await _paymentRepo.CreateAsync(new Payment
		{
			ReservationId = reservationId,
			Amount = reservation.Total,
			PaymentMethod = "Stripe",
			PaymentStatus = "Pending"
		});

		var clientSecret =
			await _paymentService.CreatePaymentIntentAsync(
				reservationId,
				reservation.Total);

		return Ok(new
		{
			ReservationId = reservationId,
			ClientSecret = clientSecret
		});
	}
}
