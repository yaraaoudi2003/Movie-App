namespace MovieProject.Dto
{
	public class ProfileDto
	{
		public int UserId { get; set; }
		public string FullName { get; set; }
		public string Email { get; set; }
		public string PhoneNumber { get; set; }
		public string ProfileImageUrl { get; set; }
		public string Address { get; set; }
		public DateTime? DateOfBirth { get; set; }
		public string Gender { get; set; }
		public DateTime CreatedDate { get; set; }
		public string UserType { get; set; }
	}
}
