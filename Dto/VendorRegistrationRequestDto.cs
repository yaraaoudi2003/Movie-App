namespace MovieProject.Dto
{
	public class VendorRegistrationRequestDto
	{
		public int UserTypeId { get; set; }
		public string FullName { get; set; } = string.Empty;
		public string Email { get; set; } = string.Empty;
		public string Password { get; set; } = string.Empty;
		public string PhoneNumber { get; set; } = string.Empty;

		// بيانات الـ vendor
		public string Position { get; set; } = string.Empty;
	}
}
