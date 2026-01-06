using Portfoilo.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portfoilo.DataAccess.Abstract
{
	public interface ICareerRepository : IGenericRepository<Career>
	{
		Task<List<Career>> GetByProfileIdAsync(int profileId);
		Task<List<Career>> GetByProfileIdOrderedAsync(int profileId);
		Task<Career?> GetCurrentJobAsync(int profileId);
	}
}
