using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MovieProject.Dto;
using MovieProject.Repository;
using System.Security.Claims;

namespace MovieProject.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class ProfileController : ControllerBase
	{
		private readonly IProfileRepository _profileRepository;
		private readonly FileService _fileService;
		private readonly IHttpContextAccessor _httpContextAccessor;

		public ProfileController(IProfileRepository profileRepository, FileService fileService, IHttpContextAccessor httpContextAccessor)
		{
			_profileRepository = profileRepository;
			_fileService = fileService;
			_httpContextAccessor = httpContextAccessor;
		}

		private int GetCurrentUserId()
		{
			try
			{
				// التحقق من أن المستخدم مصادق
				if (!_httpContextAccessor.HttpContext.User.Identity.IsAuthenticated)
				{
					throw new UnauthorizedAccessException("User is not authenticated");
				}

				// البحث عن الـ Claim بطرق مختلفة
				var userIdClaim = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)
							   ?? _httpContextAccessor.HttpContext.User.FindFirst("UserId")
							   ?? _httpContextAccessor.HttpContext.User.FindFirst("sub"); // standard JWT claim

				if (userIdClaim == null)
				{
					// لعرض جميع الـ Claims لأغراض debugging
					var allClaims = _httpContextAccessor.HttpContext.User.Claims
						.Select(c => $"{c.Type}: {c.Value}")
						.ToList();

					throw new UnauthorizedAccessException($"User ID claim not found. Available claims: {string.Join(", ", allClaims)}");
				}

				if (!int.TryParse(userIdClaim.Value, out int userId))
				{
					throw new InvalidOperationException($"Invalid user ID format: {userIdClaim.Value}");
				}

				return userId;
			}
			catch (Exception ex)
			{
				// logging هنا يمكنك إضافة
				throw new UnauthorizedAccessException("Failed to get user ID from token", ex);
			}
		}

		// GET: api/profile
		[HttpGet]
		public async Task<IActionResult> GetProfile()
		{
			var userId = GetCurrentUserId();
			var profile = await _profileRepository.GetProfileAsync(userId);

			if (profile == null)
				return NotFound(new { Success = false, Message = "الملف الشخصي غير موجود" });

			return Ok(new { Success = true, Profile = profile });
		}
		[Authorize(Roles = "Admin")]
		[HttpGet("admin/get-user-profile/{userId}")]
		public async Task<IActionResult> GetUserProfileByAdmin(int userId)
		{
			try
			{
				var profile = await _profileRepository.GetUserProfileByAdminAsync(userId);

				return Ok(new
				{
					message = "تم جلب بيانات المستخدم بنجاح ✅",
					data = profile
				});
			}
			catch (Exception ex)
			{
				return NotFound(new
				{
					message = "حدث خطأ أثناء جلب بيانات المستخدم.",
					error = ex.Message
				});
			}
		}


		// PUT: api/profile
		[HttpPut]
		public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto updateDto)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(new
				{
					Success = false,
					Message = "بيانات غير صحيحة",
					Errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))
				});
			}

			var userId = GetCurrentUserId();
			var result = await _profileRepository.UpdateProfileAsync(userId, updateDto);

			if (result)
				return Ok(new { Success = true, Message = "تم تحديث الملف الشخصي بنجاح" });
			else
				return StatusCode(500, new { Success = false, Message = "فشل في تحديث الملف الشخصي" });
		}

		// POST: api/profile/change-password
		[HttpPost("change-password")]
		public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto changePasswordDto)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(new
				{
					Success = false,
					Message = "بيانات غير صحيحة",
					Errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))
				});
			}

			var userId = GetCurrentUserId();
			var result = await _profileRepository.ChangePasswordAsync(userId, changePasswordDto);

			if (result)
				return Ok(new { Success = true, Message = "تم تغيير كلمة المرور بنجاح" });
			else
				return BadRequest(new { Success = false, Message = "كلمة المرور الحالية غير صحيحة" });
		}

		// POST: api/profile/upload-image
		[HttpPost("upload-image")]
		public async Task<IActionResult> UploadProfileImage(IFormFile image)
		{
			if (image == null || image.Length == 0)
				return BadRequest(new { Success = false, Message = "الرجاء اختيار صورة" });

			try
			{
				var userId = GetCurrentUserId();
				var imagePath = await _fileService.SaveProfileImageAsync(image, userId);
				var result = await _profileRepository.UpdateProfileImageAsync(userId, imagePath);

				if (result)
					return Ok(new { Success = true, Message = "تم رفع الصورة بنجاح", ImageUrl = imagePath });
				else
					return StatusCode(500, new { Success = false, Message = "فشل في حفظ الصورة" });
			}
			catch (ArgumentException ex)
			{
				return BadRequest(new { Success = false, Message = ex.Message });
			}
			catch (Exception)
			{
				return StatusCode(500, new { Success = false, Message = "حدث خطأ أثناء رفع الصورة" });
			}
		}

		// DELETE: api/profile/image
		[HttpDelete("image")]
		public async Task<IActionResult> DeleteProfileImage()
		{
			var userId = GetCurrentUserId();

			// أولاً: الحصول على مسار الصورة الحالية
			var profile = await _profileRepository.GetProfileAsync(userId);

			if (!string.IsNullOrEmpty(profile.ProfileImageUrl))
			{
				// حذف الملف من التخزين
				_fileService.DeleteProfileImage(profile.ProfileImageUrl);
			}

			// ثانياً: حذف المرجع من قاعدة البيانات
			var result = await _profileRepository.DeleteProfileImageAsync(userId);

			if (result)
				return Ok(new { Success = true, Message = "تم حذف الصورة بنجاح" });
			else
				return StatusCode(500, new { Success = false, Message = "فشل في حذف الصورة" });
		}
	}
}
