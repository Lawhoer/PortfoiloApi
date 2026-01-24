using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portfoilo.Business.Abstract;
using Portfoilo.Entities.DTOs;

namespace Portfoilo.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class ProjectImagesController : GenericController<ProjectImageDTO, ProjectImageCreateDTO, ProjectImageUpdateDTO>
	{
		private readonly IProjectImageService _projectImageService;

		public ProjectImagesController(IProjectImageService projectImageService) : base(projectImageService)
		{
			_projectImageService = projectImageService;
		}

		// ========== OKUMA ÝÞLEMLERÝ (Herkese Açýk) ==========

		/// <summary>
		/// Get images by project ID
		/// </summary>
		[HttpGet("ByProject/{projectId}")]
		public async Task<IActionResult> GetByProjectId(int projectId)
		{
			var result = await _projectImageService.GetByProjectIdAsync(projectId);
			return Ok(result);
		}

		/// <summary>
		/// Get images by project ID ordered by display order
		/// </summary>
		[HttpGet("ByProject/{projectId}/Ordered")]
		public async Task<IActionResult> GetByProjectIdOrdered(int projectId)
		{
			var result = await _projectImageService.GetByProjectIdOrderedAsync(projectId);
			return Ok(result);
		}

		/// <summary>
		/// Delete all images by project ID (Admin only)
		/// </summary>
		[HttpDelete("ByProject/{projectId}")]
		[Authorize]
		public async Task<IActionResult> DeleteByProjectId(int projectId)
		{
			await _projectImageService.DeleteByProjectIdAsync(projectId);
			return Ok(new { Message = "Proje görselleri silindi." });
		}
	}
}
