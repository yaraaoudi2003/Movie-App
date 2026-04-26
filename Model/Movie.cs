namespace MovieProject.Model
{
	public class Movie
	{
		public int MovieId { get; set; }
		public int MovieTypeName { get; set; }
		public int MovieTypeId { get; set; }
		public string? Image { get; set; }
		public string? Name { get; set; }
		public string? Rate { get; set; }
		public TimeSpan Time { get; set; }


	}
}
