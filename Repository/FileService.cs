namespace MovieProject.Repository
{
	public class FileService
	{
		private readonly IWebHostEnvironment _environment;

		public FileService(IWebHostEnvironment environment)
		{
			_environment = environment;
		}

		public async Task<string> SaveProfileImageAsync(IFormFile imageFile, int userId)
		{
			if (imageFile == null || imageFile.Length == 0)
				throw new ArgumentException("الملف غير صالح");

			// التحقق من نوع الملف
			var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
			var extension = Path.GetExtension(imageFile.FileName).ToLower();

			if (!allowedExtensions.Contains(extension))
				throw new ArgumentException("نوع الملف غير مدعوم");

			// إنشاء اسم فريد للملف
			var fileName = $"profile_{userId}_{DateTime.Now:yyyyMMddHHmmss}{extension}";
			var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "profiles");

			// إنشاء المجلد إذا لم يكن موجوداً
			if (!Directory.Exists(uploadsFolder))
				Directory.CreateDirectory(uploadsFolder);

			var filePath = Path.Combine(uploadsFolder, fileName);

			// حفظ الملف
			using (var stream = new FileStream(filePath, FileMode.Create))
			{
				await imageFile.CopyToAsync(stream);
			}

			// إرجاع المسار النسبي
			return $"/uploads/profiles/{fileName}";
		}

		public bool DeleteProfileImage(string imagePath)
		{
			if (string.IsNullOrEmpty(imagePath))
				return false;

			var fullPath = Path.Combine(_environment.WebRootPath, imagePath.TrimStart('/'));

			if (File.Exists(fullPath))
			{
				File.Delete(fullPath);
				return true;
			}

			return false;
		}
	}
}
