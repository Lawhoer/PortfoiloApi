using Portfoilo.Entities;

namespace Portfoilo.DataAccess.Abstract
{
	public interface IAdminRepository : IGenericRepository<Admin>
	{
		/// <summary>
		/// Admin şifresini günceller
		/// </summary>
		Task ChangePasswordAsync(int id, string newPasswordHash);

		/// <summary>
		/// Kullanıcı adının var olup olmadığını kontrol eder (Hızlı - Any() kullanır)
		/// </summary>
		Task<bool> UsernameExistsAsync(string username);

		/// <summary>
		/// Kullanıcı adına göre admin getirir
		/// </summary>
		Task<Admin?> GetByUsernameAsync(string username);
	}
}
