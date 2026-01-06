using Portfoilo.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portfoilo.DataAccess.Abstract
{
	public interface ISocialRepository : IGenericRepository<Social>
	{
		Task<List<Social>> GetByProfileIdAsync(int profileId);
		Task<Social?> GetByPlatformNameAsync(int profileId, string platformName);
	}
}
