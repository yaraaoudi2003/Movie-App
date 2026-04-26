namespace MovieProject.Model
{
	public class Reservation
	{
		public int ReservationId { get; set; }
		public int UserId { get; set; }
		public string TicketType { get; set; }
		public int NumberOfTickets { get; set; }
		public string? SnackType { get; set; }
		public string? SnackPrice { get; set; }
		public decimal Total { get; set; }
		public DateTime ReservationDate { get; set; }
	}
}
