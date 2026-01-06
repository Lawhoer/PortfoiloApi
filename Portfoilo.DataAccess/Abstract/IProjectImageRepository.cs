using Portfoilo.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portfoilo.DataAccess.Abstract
{
	public interface IProjectImageRepository : IGenericRepository<ProjectImage>
	{
		Task<List<ProjectImage>> GetByProjectIdAsync(int projectId);
		Task<List<ProjectImage>> GetByProjectIdOrderedAsync(int projectId);
		Task DeleteByProjectIdAsync(int projectId);
	}
}
