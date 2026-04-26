namespace MovieProject.Dto
{
	public class CreatePaymentRequestDto
	{
		public int UserId { get; set; }
		public int NumberOfTickets { get; set; }
		public string TicketType { get; set; } = "Normal";
		public string SnackType { get; set; } = "No Snack";
		public decimal SnackPrice { get; set; } = 0m; // يمكنك تمريره من الواجهة أو قراءته من DB
		public string PaymentMethod { get; set; } = "card";
	}
}
