using Portfoilo.Business.Abstract;
using Portfoilo.DataAccess.Abstract;
using Portfoilo.Entities;
using Portfoilo.Entities.Exceptions;

namespace Portfoilo.Business.Concrete
{
	public class ProjectManager : GenericManager<Project>, IProjectService
	{
		private readonly IProjectRepository _projectRepository;

		public ProjectManager(IProjectRepository projectRepository) : base(projectRepository)
		{
			_projectRepository = projectRepository;
		}

		public async Task<List<Project>> GetByProfileIdAsync(int profileId)
		{
			return await _projectRepository.GetByProfileIdAsync(profileId);
		}

		public async Task<List<Project>> GetByProfileIdOrderedAsync(int profileId)
		{
			return await _projectRepository.GetByProfileIdOrderedAsync(profileId);
		}

		public async Task<Project> GetWithImagesAsync(int projectId)
		{
			var result = await _projectRepository.GetWithImagesAsync(projectId);
			if (result == null)
				throw new NotFoundException($"{projectId} ID'li proje bulunamadý.");
			return result;
		}

		public async Task<List<Project>> GetRecentProjectsAsync(int profileId, int count)
		{
			return await _projectRepository.GetRecentProjectsAsync(profileId, count);
		}
	}
}
