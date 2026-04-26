using System.ComponentModel.DataAnnotations;

namespace MovieProject.Dto
{
	public class AllUserDto
	{
		public string FullName { get; set; }

		[MaxLength(255)]
		public string Email { get; set; }

		[MaxLength(255)]
		public string Password { get; set; }

		[MaxLength(255)]
		public string PhoneNumber { get; set; }
		public string ProfileImage { get; set; }
		public string Address { get; set; }
		public DateTime? DateOfBirth { get; set; }
		public string Gender { get; set; }
		public string Name { get; set; }
	}
}
