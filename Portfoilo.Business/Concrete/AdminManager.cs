using Portfoilo.Business.Abstract;
using Portfoilo.DataAccess.Abstract;
using Portfoilo.Entities;

namespace Portfoilo.Business.Concrete
{
	public class AdminManager : GenericManager<Admin>, IAdminService
	{
		private readonly IAdminRepository _adminRepository;

		public AdminManager(IAdminRepository adminRepository) : base(adminRepository)
		{
			_adminRepository = adminRepository;
		}

		public async Task ChangePassword(int id, string newPassword)
		{
			// hash oluþturma kodu
			string newPasswordhash = "sdf";
			await _adminRepository.ChangePassword(id, newPasswordhash);
		}

		public async Task<bool> ValidateCredentials(string username, string passwordHash)
		{
			return await _adminRepository.ValidateCredentials(username, passwordHash);
		}
	}
}
