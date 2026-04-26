using MovieProject.Dto;

namespace MovieProject.Repository
{
	public interface IVendorRepository
	{
		Task<int> AddVendorWithUserAsync(VendorRegistrationRequestDto request);
		Task<bool> DeleteVendorAsync(int vendorId);
		Task<IEnumerable<VendorDetailsDto>> GetAllVendorsWithUserAsync();
	}
}
