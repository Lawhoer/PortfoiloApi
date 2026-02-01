using Microsoft.EntityFrameworkCore;
using Portfoilo.DataAccess.Abstract;
using Portfoilo.Entities;

namespace Portfoilo.DataAccess.Contrete
{
	public class AdminRepository : GenericRepository<Admin>, IAdminRepository
	{
		public AdminRepository(PortfoiloDbContext context) : base(context)
		{
		}

		/// <inheritdoc />
		public async Task ChangePasswordAsync(int id, string newPasswordHash)
		{
			var admin = await _context.Admins.FindAsync(id);
			if (admin != null)
			{
				admin.Password_hash = newPasswordHash;
				await _context.SaveChangesAsync();
			}
		}

		/// <inheritdoc />
		public async Task<bool> UsernameExistsAsync(string username)
		{
			return await _context.Admins.AnyAsync(a => a.Username == username);
		}

		/// <inheritdoc />
		public async Task<Admin?> GetByUsernameAsync(string username)
		{
			return await _context.Admins.FirstOrDefaultAsync(a => a.Username == username);
		}
	}
}
