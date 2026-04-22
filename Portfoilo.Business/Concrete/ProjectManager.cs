using AutoMapper;
using Portfoilo.Business.Abstract;
using Portfoilo.DataAccess.Abstract;
using Portfoilo.Entities;
using Portfoilo.Entities.DTOs;
using Portfoilo.Entities.Exceptions;

namespace Portfoilo.Business.Concrete
{
	public class ProjectManager : GenericManager<Project, ProjectDTO, ProjectCreateDTO, ProjectUpdateDTO>, IProjectService
	{
		private readonly IProjectRepository _projectRepository;

		public ProjectManager(IProjectRepository projectRepository, IMapper mapper) : base(projectRepository, mapper)
		{
			_projectRepository = projectRepository;
		}

		public async Task<List<ProjectDTO>> GetByProfileIdAsync(int profileId)
		{
			var entities = await _projectRepository.GetByProfileIdAsync(profileId);
			return _mapper.Map<List<ProjectDTO>>(entities);
		}

		public async Task<List<ProjectDTO>> GetByProfileIdOrderedAsync(int profileId)
		{
			var entities = await _projectRepository.GetByProfileIdOrderedAsync(profileId);
			return _mapper.Map<List<ProjectDTO>>(entities);
		}

		public async Task<ProjectDTO?> GetWithImagesAsync(int projectId)
		{
			var entity = await _projectRepository.GetWithImagesAsync(projectId);
			if (entity == null)
				throw new NotFoundException($"{projectId} ID'li proje bulunamad�.");
			return _mapper.Map<ProjectDTO>(entity);
		}

		public async Task<List<ProjectDTO>> GetRecentProjectsAsync(int profileId, int count)
		{
			var entities = await _projectRepository.GetRecentProjectsAsync(profileId, count);
			return _mapper.Map<List<ProjectDTO>>(entities);
		}

		public async Task<List<ProjectDTO>> GetPublishedByProfileIdAsync(int profileId)
		{
			var entities = await _projectRepository.GetPublishedByProfileIdAsync(profileId);
			return _mapper.Map<List<ProjectDTO>>(entities);
		}

		public async Task<List<ProjectDTO>> GetPublishedByProfileIdOrderedAsync(int profileId)
		{
			var entities = await _projectRepository.GetPublishedByProfileIdOrderedAsync(profileId);
			return _mapper.Map<List<ProjectDTO>>(entities);
		}
	}
}
