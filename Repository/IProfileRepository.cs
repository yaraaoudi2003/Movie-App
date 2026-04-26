using MovieProject.Dto;

namespace MovieProject.Repository
{
	public interface IProfileRepository
	{
		Task<ProfileDto> GetProfileAsync(int userId);
		Task<ProfileDto> GetUserProfileByAdminAsync(int userId);
		Task<bool> UpdateProfileAsync(int userId, UpdateProfileDto updateDto);
		Task<bool> ChangePasswordAsync(int userId, ChangePasswordDto changePasswordDto);
		Task<bool> UpdateProfileImageAsync(int userId, string imagePath);
		Task<bool> DeleteProfileImageAsync(int userId);
	}
}
