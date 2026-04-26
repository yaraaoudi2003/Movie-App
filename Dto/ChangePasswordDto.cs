using System.ComponentModel.DataAnnotations;

namespace MovieProject.Dto
{
	public class ChangePasswordDto
	{
		[Required(ErrorMessage = "كلمة المرور الحالية مطلوبة")]
		public string CurrentPassword { get; set; }

		[Required(ErrorMessage = "كلمة المرور الجديدة مطلوبة")]
		[MinLength(6, ErrorMessage = "كلمة المرور يجب أن تكون على الأقل 6 أحرف")]
		public string NewPassword { get; set; }

		[Required(ErrorMessage = "تأكيد كلمة المرور مطلوب")]
		[Compare("NewPassword", ErrorMessage = "كلمة المرور وتأكيدها غير متطابقين")]
		public string ConfirmNewPassword { get; set; }
	}
}
