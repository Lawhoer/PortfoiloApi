using Portfoilo.Entities.DTOs;

namespace Portfoilo.Business.Abstract
{
	public interface IAdminService : IGenericService<AdminDTO, AdminCreateDTO, AdminUpdateDTO>
	{
		Task ChangePassword(int id, string currentPassword, string newPassword);
		Task<bool> ValidateCredentials(string username, string password);
		Task<AdminDTO?> GetByUsernameAsync(string username);
	}
}
