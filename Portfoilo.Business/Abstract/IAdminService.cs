using Portfoilo.Entities.DTOs;

namespace Portfoilo.Business.Abstract
{
	public interface IAdminService : IGenericService<AdminDTO, AdminCreateDTO, AdminUpdateDTO>
	{
		/// <summary>
		/// Admin giriþi yapar ve JWT token döner
		/// </summary>
		Task<LoginResponseDTO> LoginAsync(AdminLoginDTO loginDto);

		/// <summary>
		/// Admin þifresini deðiþtirir
		/// </summary>
		Task ChangePasswordAsync(int id, string currentPassword, string newPassword);

		/// <summary>
		/// Kullanýcý adýna göre admin getirir
		/// </summary>
		Task<AdminDTO?> GetByUsernameAsync(string username);
	}
}
