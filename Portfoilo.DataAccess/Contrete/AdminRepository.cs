using Microsoft.EntityFrameworkCore;
using Portfoilo.DataAccess.Abstract;
using Portfoilo.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portfoilo.DataAccess.Contrete
{
	public class AdminRepository : GenericRepository<Admin>, IAdminRepository
	{
		public AdminRepository(PortfoiloDbContext context) : base(context)
		{
		}

		public async Task ChangePassword(int id, string newPasswordHash)
		{
			var admin = await _context.Admins.FindAsync(id);
			if (admin != null)
			{
				admin.Password_hash = newPasswordHash;
				await _context.SaveChangesAsync();
			}
		}

		public async Task<bool> ValidateCredentials(string username, string passwordHash)
		{
            return await _context.Admins.AnyAsync(a => a.Username == username && a.Password_hash == passwordHash);
		}

		public async Task<Admin?> GetByUsernameAsync(string username)
		{
			return await _context.Admins.FirstOrDefaultAsync(a => a.Username == username);
		}
	}
}
