using Portfoilo.Entities.DTOs;

namespace Portfoilo.Business.Abstract
{
	public interface IProjectImageService : IGenericService<ProjectImageDTO, ProjectImageCreateDTO, ProjectImageUpdateDTO>
	{
		Task<List<ProjectImageDTO>> GetByProjectIdAsync(int projectId);
		Task<List<ProjectImageDTO>> GetByProjectIdOrderedAsync(int projectId);
		Task DeleteByProjectIdAsync(int projectId);
	}
}
