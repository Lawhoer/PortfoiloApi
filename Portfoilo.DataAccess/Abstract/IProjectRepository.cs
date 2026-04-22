using Portfoilo.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portfoilo.DataAccess.Abstract
{
	public interface IProjectRepository : IGenericRepository<Project>
	{
		Task<List<Project>> GetByProfileIdAsync(int profileId);
		Task<List<Project>> GetByProfileIdOrderedAsync(int profileId);
		Task<Project?> GetWithImagesAsync(int projectId);
		Task<List<Project>> GetRecentProjectsAsync(int profileId, int count);
		Task<List<Project>> GetPublishedByProfileIdAsync(int profileId);
		Task<List<Project>> GetPublishedByProfileIdOrderedAsync(int profileId);
	}
}
