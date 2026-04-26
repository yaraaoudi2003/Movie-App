using MovieProject.Model;

namespace MovieProject.Dto
{
	public class Movie2Dto
	{
		public int MovieId { get; set; }
		public string Name { get; set; } = "";
		public string Image { get; set; } = "";
		public string Rate { get; set; } = "";
	
		public string MovieTypeName { get; set; } = "";

		public List<ShowDayDto>? ShowTimes { get; set; }
	}
}
