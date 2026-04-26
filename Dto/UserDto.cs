using System.ComponentModel.DataAnnotations;

namespace MovieProject.Dto
{
	public class UserDto
	{
		[Required(ErrorMessage = "الاسم الكامل مطلوب")]
		[StringLength(50, ErrorMessage = "الاسم لا يمكن أن يزيد عن 50 حرف")]
		public string FullName { get; set; }

		[Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
		[EmailAddress(ErrorMessage = "صيغة البريد الإلكتروني غير صحيحة")]
		public string Email { get; set; }

		[Required(ErrorMessage = "كلمة المرور مطلوبة")]
		[MinLength(6, ErrorMessage = "كلمة المرور يجب أن تكون على الأقل 6 أحرف")]
		public string Password { get; set; }

		[Required(ErrorMessage = "تأكيد كلمة المرور مطلوب")]
		[Compare("Password", ErrorMessage = "كلمة المرور وتأكيدها غير متطابقين")]
		public string ConfirmPassword { get; set; }

		[Phone(ErrorMessage = "صيغة رقم الهاتف غير صحيحة")]
		public string PhoneNumber { get; set; }
	}
}
