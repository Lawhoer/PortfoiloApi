using Portfoilo.Entities;

namespace Portfoilo.Business.Abstract
{
	public interface IProjectImageService : IGenericService<ProjectImage>
	{
		Task<List<ProjectImage>> GetByProjectIdAsync(int projectId);
		Task<List<ProjectImage>> GetByProjectIdOrderedAsync(int projectId);
		Task DeleteByProjectIdAsync(int projectId);
	}
}
