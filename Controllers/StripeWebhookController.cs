using Microsoft.AspNetCore.Mvc;
using MovieProject.Repository;
using Stripe;

[ApiController]
[Route("api/webhooks")]
public class StripeWebhookController : ControllerBase
{
	private readonly IConfiguration _config;
	private readonly IPaymentRepository _paymentRepo;

	public StripeWebhookController(
		IConfiguration config,
		IPaymentRepository paymentRepo)
	{
		_config = config;
		_paymentRepo = paymentRepo;
	}

	[HttpPost("stripe")]
	public async Task<IActionResult> Handle()
	{
		var json = await new StreamReader(Request.Body).ReadToEndAsync();
		var signature = Request.Headers["Stripe-Signature"];

		try
		{
			var stripeEvent = EventUtility.ConstructEvent(
				json,
				signature,
				_config["Stripe:WebhookSecret"]);

			if (stripeEvent.Type == "payment_intent.succeeded")
			{
				var intent = stripeEvent.Data.Object as PaymentIntent;
				int reservationId =
					int.Parse(intent.Metadata["reservationId"]);

				await _paymentRepo
					.UpdateStatusByReservationIdAsync(
						reservationId,
						"Completed");
			}

			return Ok();
		}
		catch
		{
			return BadRequest();
		}
	}
}
