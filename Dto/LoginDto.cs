using System.ComponentModel.DataAnnotations;

namespace MovieProject.Dto
{
	public class LoginDto
	{
		[Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
		[EmailAddress(ErrorMessage = "صيغة البريد الإلكتروني غير صحيحة")]
		public string Email { get; set; }

		[Required(ErrorMessage = "كلمة المرور مطلوبة")]
		public string Password { get; set; }
	}
}
