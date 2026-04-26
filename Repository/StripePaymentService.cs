using MovieProject.Repository;
using Stripe;

public class StripePaymentService : IPaymentService
{
	public StripePaymentService(IConfiguration config)
	{
		StripeConfiguration.ApiKey = config["Stripe:SecretKey"];
	}

	public async Task<string> CreatePaymentIntentAsync(int reservationId, decimal amount)
	{
		var options = new PaymentIntentCreateOptions
		{
			Amount = (long)(amount * 100),
			Currency = "usd",
			AutomaticPaymentMethods = new()
			{
				Enabled = true
			},
			Metadata = new Dictionary<string, string>
			{
				{ "reservationId", reservationId.ToString() }
			}
		};

		var service = new PaymentIntentService();
		var intent = await service.CreateAsync(options);

		return intent.ClientSecret;
	}
}
