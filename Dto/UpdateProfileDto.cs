using System.ComponentModel.DataAnnotations;

namespace MovieProject.Dto
{
	public class UpdateProfileDto
	{
		[Required(ErrorMessage = "الاسم الكامل مطلوب")]
		[StringLength(100, ErrorMessage = "الاسم لا يمكن أن يزيد عن 100 حرف")]
		public string FullName { get; set; }

		[Phone(ErrorMessage = "صيغة رقم الهاتف غير صحيحة")]
		public string PhoneNumber { get; set; }

		public string Address { get; set; }

		[DataType(DataType.Date)]
		public DateTime? DateOfBirth { get; set; }

		public string Gender { get; set; } // Male, Female, Other
	}
}
