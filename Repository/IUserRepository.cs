using MovieProject.Dto;
using MovieProject.Model;

namespace MovieProject.Repository
{
	public interface IUserRepository
	{
		Task<int> AddBaseUserAsync(User user, string userTypeName);
		Task<bool> AddAdminUserAsync(User user, string userTypeName, string position);
		Task<LoginResult> Login(Login login);
		Task<IEnumerable<AllUserDto>> GetAllUserssAsync();
	}
}
