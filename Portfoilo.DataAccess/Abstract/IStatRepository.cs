using Portfoilo.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portfoilo.DataAccess.Abstract
{
	public interface IStatRepository : IGenericRepository<Stat>
	{
		Task<List<Stat>> GetByProfileIdAsync(int profileId);
		Task<List<Stat>> GetByProfileIdOrderedAsync(int profileId);
	}
}
