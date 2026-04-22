using Portfoilo.Entities.DTOs;

namespace Portfoilo.Business.Abstract
{
	public interface IProjectService : IGenericService<ProjectDTO, ProjectCreateDTO, ProjectUpdateDTO>
	{
		Task<List<ProjectDTO>> GetByProfileIdAsync(int profileId);
		Task<List<ProjectDTO>> GetByProfileIdOrderedAsync(int profileId);
		Task<ProjectDTO?> GetWithImagesAsync(int projectId);
		Task<List<ProjectDTO>> GetRecentProjectsAsync(int profileId, int count);
		Task<List<ProjectDTO>> GetPublishedByProfileIdAsync(int profileId);
		Task<List<ProjectDTO>> GetPublishedByProfileIdOrderedAsync(int profileId);
	}
}
