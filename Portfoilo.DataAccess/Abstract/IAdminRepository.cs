using Portfoilo.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portfoilo.DataAccess.Abstract
{
	public interface IAdminRepository : IGenericRepository<Admin>
	{
		Task ChangePassword(int id, string newPasswordHash);
		Task<bool> ValidateCredentials(string username, string passwordHash);
		Task<Admin?> GetByUsernameAsync(string username);
	}
}
