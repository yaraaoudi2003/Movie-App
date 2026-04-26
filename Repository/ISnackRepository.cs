using MovieProject.Model;

namespace MovieProject.Repository
{
	public interface ISnackRepository
	{
		Task<int> AddSnackAsync(Snack snack);
		Task<IEnumerable<Snack>> GetAllAsync();
		Task<Snack?> GetByIdAsync(int id);
		Task<bool> UpdateRestaurantUserAsync(Snack newSnack);
		Task<bool> DeleteSnackAsync(int id);
		Task<Snack?> GetByNameAsync(string name);

	}
}
