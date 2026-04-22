using Microsoft.AspNetCore.Mvc;
using Portfoilo.Business.Abstract;
using Portfoilo.Entities.DTOs;

namespace Portfoilo.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class ProjectsController : GenericController<ProjectDTO, ProjectCreateDTO, ProjectUpdateDTO>
	{
		private readonly IProjectService _projectService;

		public ProjectsController(IProjectService projectService) : base(projectService)
		{
			_projectService = projectService;
		}

		/// <summary>
		/// Get projects by profile ID
		/// </summary>
		[HttpGet("ByProfile/{profileId}")]
		public async Task<IActionResult> GetByProfileId(int profileId)
		{
			var result = await _projectService.GetByProfileIdAsync(profileId);
			return Ok(result);
		}

		/// <summary>
		/// Get projects by profile ID ordered by display order
		/// </summary>
		[HttpGet("ByProfile/{profileId}/Ordered")]
		public async Task<IActionResult> GetByProfileIdOrdered(int profileId)
		{
			var result = await _projectService.GetByProfileIdOrderedAsync(profileId);
			return Ok(result);
		}

		/// <summary>
		/// Get project with images
		/// </summary>
		[HttpGet("{id}/WithImages")]
		public async Task<IActionResult> GetWithImages(int id)
		{
			var result = await _projectService.GetWithImagesAsync(id);
			return Ok(result);
		}

		/// <summary>
		/// Get recent projects by profile ID
		/// </summary>
		[HttpGet("ByProfile/{profileId}/Recent/{count}")]
		public async Task<IActionResult> GetRecentProjects(int profileId, int count)
		{
			var result = await _projectService.GetRecentProjectsAsync(profileId, count);
			return Ok(result);
		}

		/// <summary>
		/// Get only published projects by profile ID
		/// </summary>
		[HttpGet("ByProfile/{profileId}/Published")]
		public async Task<IActionResult> GetPublishedByProfileId(int profileId)
		{
			var result = await _projectService.GetPublishedByProfileIdAsync(profileId);
			return Ok(result);
		}

		/// <summary>
		/// Get only published projects by profile ID ordered by display order
		/// </summary>
		[HttpGet("ByProfile/{profileId}/Published/Ordered")]
		public async Task<IActionResult> GetPublishedByProfileIdOrdered(int profileId)
		{
			var result = await _projectService.GetPublishedByProfileIdOrderedAsync(profileId);
			return Ok(result);
		}
	}
}
