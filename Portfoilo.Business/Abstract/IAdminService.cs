using Portfoilo.Entities;

namespace Portfoilo.Business.Abstract
{
	public interface IAdminService : IGenericService<Admin>
	{
		Task ChangePassword(int id, string newPassword);
		Task<bool> ValidateCredentials(string username, string password);
	}
}
