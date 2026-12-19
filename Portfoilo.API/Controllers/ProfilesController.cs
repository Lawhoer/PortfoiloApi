using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portfoilo.Business.Abstract;
using Portfoilo.Entities.DTOs;

namespace Portfoilo.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class ProfilesController : GenericController<ProfileDTO, ProfileCreateDTO, ProfileUpdateDTO>
	{
		private readonly IProfileService _profileService;

		public ProfilesController(IProfileService profileService) : base(profileService)
		{
			_profileService = profileService;
		}

		/// <summary>
		/// Get profile with all relations, including messages (Admin only)
		/// </summary>
		[HttpGet("{id}/WithAllRelations")]
		[Authorize]
		public async Task<IActionResult> GetWithAllRelations(int id)
		{
			var result = await _profileService.GetWithAllRelationsAsync(id);
			return Ok(result);
		}

		/// <summary>
		/// Get profile with careers
		/// </summary>
		[HttpGet("{id}/WithCareers")]
		public async Task<IActionResult> GetWithCareers(int id)
		{
			var result = await _profileService.GetWithCareersAsync(id);
			return Ok(result);
		}

		/// <summary>
		/// Get profile with projects
		/// </summary>
		[HttpGet("{id}/WithProjects")]
		public async Task<IActionResult> GetWithProjects(int id)
		{
			var result = await _profileService.GetWithProjectsAsync(id);
			return Ok(result);
		}

		/// <summary>
		/// Get profile with stats
		/// </summary>
		[HttpGet("{id}/WithStats")]
		public async Task<IActionResult> GetWithStats(int id)
		{
			var result = await _profileService.GetWithStatsAsync(id);
			return Ok(result);
		}

		/// <summary>
		/// Get profile with playlists
		/// </summary>
		[HttpGet("{id}/WithPlaylists")]
		public async Task<IActionResult> GetWithPlaylists(int id)
		{
			var result = await _profileService.GetWithPlaylistsAsync(id);
			return Ok(result);
		}

		/// <summary>
		/// Get profile with messages (Admin only)
		/// </summary>
		[HttpGet("{id}/WithMessages")]
		[Authorize]
		public async Task<IActionResult> GetWithMessages(int id)
		{
			var result = await _profileService.GetWithMessagesAsync(id);
			return Ok(result);
		}

		/// <summary>
		/// Get profile with socials
		/// </summary>
		[HttpGet("{id}/WithSocials")]
		public async Task<IActionResult> GetWithSocials(int id)
		{
			var result = await _profileService.GetWithSocialsAsync(id);
			return Ok(result);
		}
	}
}
