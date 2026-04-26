namespace MovieProject.Model
{
	public class ShowDayDto
	{
		public DateTime Date { get; set; }
		public List<TimeSpan> Times { get; set; } = new();
	}
}
