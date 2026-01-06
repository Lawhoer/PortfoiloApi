using Microsoft.AspNetCore.Mvc;
using Portfoilo.Business.Abstract;
using Portfoilo.Entities;

namespace Portfoilo.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class ProfilesController : GenericController<Profile>
	{
		private readonly IProfileService _profileService;

		public ProfilesController(IProfileService profileService) : base(profileService)
		{
			_profileService = profileService;
		}

		/// <summary>
		/// Get profile with all relations
		/// </summary>
		[HttpGet("{id}/WithAllRelations")]
		public async Task<IActionResult> GetWithAllRelations(int id)
		{
			var result = await _profileService.GetWithAllRelationsAsync(id);
			if (result == null)
				return NotFound();
			return Ok(result);
		}

		/// <summary>
		/// Get profile with careers
		/// </summary>
		[HttpGet("{id}/WithCareers")]
		public async Task<IActionResult> GetWithCareers(int id)
		{
			var result = await _profileService.GetWithCareersAsync(id);
			if (result == null)
				return NotFound();
			return Ok(result);
		}

		/// <summary>
		/// Get profile with projects
		/// </summary>
		[HttpGet("{id}/WithProjects")]
		public async Task<IActionResult> GetWithProjects(int id)
		{
			var result = await _profileService.GetWithProjectsAsync(id);
			if (result == null)
				return NotFound();
			return Ok(result);
		}

		/// <summary>
		/// Get profile with stats
		/// </summary>
		[HttpGet("{id}/WithStats")]
		public async Task<IActionResult> GetWithStats(int id)
		{
			var result = await _profileService.GetWithStatsAsync(id);
			if (result == null)
				return NotFound();
			return Ok(result);
		}

		/// <summary>
		/// Get profile with playlists
		/// </summary>
		[HttpGet("{id}/WithPlaylists")]
		public async Task<IActionResult> GetWithPlaylists(int id)
		{
			var result = await _profileService.GetWithPlaylistsAsync(id);
			if (result == null)
				return NotFound();
			return Ok(result);
		}

		/// <summary>
		/// Get profile with messages
		/// </summary>
		[HttpGet("{id}/WithMessages")]
		public async Task<IActionResult> GetWithMessages(int id)
		{
			var result = await _profileService.GetWithMessagesAsync(id);
			if (result == null)
				return NotFound();
			return Ok(result);
		}

		/// <summary>
		/// Get profile with socials
		/// </summary>
		[HttpGet("{id}/WithSocials")]
		public async Task<IActionResult> GetWithSocials(int id)
		{
			var result = await _profileService.GetWithSocialsAsync(id);
			if (result == null)
				return NotFound();
			return Ok(result);
		}
	}
}
