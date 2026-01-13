using Portfoilo.Business.Abstract;
using Portfoilo.DataAccess.Abstract;
using Portfoilo.Entities;
using Portfoilo.Entities.Exceptions;

namespace Portfoilo.Business.Concrete
{
	public class ProjectImageManager : GenericManager<ProjectImage>, IProjectImageService
	{
		private readonly IProjectImageRepository _projectImageRepository;

		public ProjectImageManager(IProjectImageRepository projectImageRepository) : base(projectImageRepository)
		{
			_projectImageRepository = projectImageRepository;
		}

		public async Task<List<ProjectImage>> GetByProjectIdAsync(int projectId)
		{
			return await _projectImageRepository.GetByProjectIdAsync(projectId);
		}

		public async Task<List<ProjectImage>> GetByProjectIdOrderedAsync(int projectId)
		{
			return await _projectImageRepository.GetByProjectIdOrderedAsync(projectId);
		}

		public async Task DeleteByProjectIdAsync(int projectId)
		{
			await _projectImageRepository.DeleteByProjectIdAsync(projectId);
		}
	}
}
