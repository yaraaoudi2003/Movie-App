using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MovieProject.Dto;
using MovieProject.Repository;

namespace MovieProject.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	[Authorize(Roles = "Admin")]
	public class VendorsController : ControllerBase
	{
		private readonly IVendorRepository _vendorRepository;

		public VendorsController(IVendorRepository vendorRepository)
		{
			_vendorRepository = vendorRepository;
		}

		// ✅ إضافة Vendor + User في نفس العملية
		[HttpPost]
		public async Task<IActionResult> AddVendorWithUser([FromBody] VendorRegistrationRequestDto request)
		{
			if (request == null) return BadRequest("Invalid data.");

			var vendorId = await _vendorRepository.AddVendorWithUserAsync(request);

			return Ok(new
			{
				Message = "Vendor and User added successfully",
				VendorId = vendorId
			});
		}

		[HttpDelete("{vendorId:int}")]
		public async Task<IActionResult> DeleteVendor(int vendorId)
		{
			try
			{
				bool deleted = await _vendorRepository.DeleteVendorAsync(vendorId);

				if (!deleted)
					return NotFound(new { message = "لم يتم العثور على البائع المطلوب ❌" });

				return Ok(new { message = "تم حذف البائع والمستخدم المرتبط به بنجاح ✅" });
			}
			catch (Exception ex)
			{
				return StatusCode(500, new
				{
					message = "حدث خطأ أثناء حذف البائع",
					error = ex.Message
				});
			}
		}
		[HttpGet("with-users")]
		public async Task<IActionResult> GetAllVendorsWithUsers()
		{
			var vendors = await _vendorRepository.GetAllVendorsWithUserAsync();
			return Ok(vendors);
		}
	}
}
