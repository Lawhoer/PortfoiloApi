using AutoMapper;
using Portfoilo.Business.Abstract;
using Portfoilo.DataAccess.Abstract;
using Portfoilo.Entities;
using Portfoilo.Entities.DTOs;

namespace Portfoilo.Business.Concrete
{
	public class ProjectImageManager : GenericManager<ProjectImage, ProjectImageDTO, ProjectImageCreateDTO, ProjectImageUpdateDTO>, IProjectImageService
	{
		private readonly IProjectImageRepository _projectImageRepository;

		public ProjectImageManager(IProjectImageRepository projectImageRepository, IMapper mapper) : base(projectImageRepository, mapper)
		{
			_projectImageRepository = projectImageRepository;
		}

		public async Task<List<ProjectImageDTO>> GetByProjectIdAsync(int projectId)
		{
			var entities = await _projectImageRepository.GetByProjectIdAsync(projectId);
			return _mapper.Map<List<ProjectImageDTO>>(entities);
		}

		public async Task<List<ProjectImageDTO>> GetByProjectIdOrderedAsync(int projectId)
		{
			var entities = await _projectImageRepository.GetByProjectIdOrderedAsync(projectId);
			return _mapper.Map<List<ProjectImageDTO>>(entities);
		}

		public async Task DeleteByProjectIdAsync(int projectId)
		{
			await _projectImageRepository.DeleteByProjectIdAsync(projectId);
		}
	}
}
