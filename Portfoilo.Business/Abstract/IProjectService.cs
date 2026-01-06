using Portfoilo.Entities;

namespace Portfoilo.Business.Abstract
{
	public interface IProjectService : IGenericService<Project>
	{
		Task<List<Project>> GetByProfileIdAsync(int profileId);
		Task<List<Project>> GetByProfileIdOrderedAsync(int profileId);
		Task<Project?> GetWithImagesAsync(int projectId);
		Task<List<Project>> GetRecentProjectsAsync(int profileId, int count);
	}
}
