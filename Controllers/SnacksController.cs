using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MovieProject.Dto;
using MovieProject.Model;
using MovieProject.Repository;

namespace MovieProject.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	[Authorize(Roles = "Vendor")]
	public class SnacksController : ControllerBase
	{
		private readonly ISnackRepository _repo;

		public SnacksController(ISnackRepository repo)
		{
			_repo = repo;
		}

		// يضيف Snack جديد (فقط الأدمن يقدر)
		[HttpPost]
		
		public async Task<IActionResult> AddSnack([FromBody] Snack snack)
		{
			var id = await _repo.AddSnackAsync(snack);
			return CreatedAtAction(nameof(GetById), new { id }, snack);
		}

		// يجيب كل السناكات
		[HttpGet]
		[AllowAnonymous]

		public async Task<IActionResult> GetAll()
		{
			var snacks = await _repo.GetAllAsync();
			return Ok(snacks);
		}

		// يجيب سناك حسب Id
		[HttpGet("{id}")]
		public async Task<IActionResult> GetById(int id)
		{
			var snack = await _repo.GetByIdAsync(id);
			if (snack == null) return NotFound();
			return Ok(snack);
		}

		/*[HttpPut("{id}")]
		public async Task<IActionResult> UpdateSnack(int id, [FromBody] Snack snack)
		{
			if (id != snack.SnackId) return BadRequest("SnackId mismatch");

			var updated = await _repo.UpdateSnackAsync(snack);
			if (!updated) return NotFound();

			return NoContent();
		}
		*/
		[HttpPut("update")]
		public async Task<IActionResult> UpdateRestaurantUser([FromBody] UpdateSnackDto dto)
		{
			if (dto == null || dto.snack == null )
				return BadRequest("البيانات ناقصة");

			try
			{

				var snack = new Snack
				{
					SnackId = dto.snack.SnackId,
					Name = dto.snack.Name,
					Type = dto.snack.Type,
					Price = dto.snack.Price,
					Image = dto.snack.Image
				};


				bool updated = await _repo.UpdateRestaurantUserAsync(snack);

				if (updated)
					return Ok("تم التحديث بنجاح");
				else
					return NotFound("لم يتم العثور على البيانات أو لم يتم التعديل");
			}
			catch (Exception ex)
			{
				return StatusCode(500, $"حدث خطأ: {ex.Message}");

			}

		}
		// ✅ Delete snack
		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteSnack(int id)
		{
			var deleted = await _repo.DeleteSnackAsync(id);
			if (!deleted) return NotFound();

			return NoContent();
		}
	}
}
