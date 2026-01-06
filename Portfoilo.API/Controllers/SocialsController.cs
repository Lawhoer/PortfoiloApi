using Microsoft.AspNetCore.Mvc;
using Portfoilo.Business.Abstract;
using Portfoilo.Entities;

namespace Portfoilo.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class SocialsController : GenericController<Social>
	{
		private readonly ISocialService _socialService;

		public SocialsController(ISocialService socialService) : base(socialService)
		{
			_socialService = socialService;
		}

		/// <summary>
		/// Get socials by profile ID
		/// </summary>
		[HttpGet("ByProfile/{profileId}")]
		public async Task<IActionResult> GetByProfileId(int profileId)
		{
			var result = await _socialService.GetByProfileIdAsync(profileId);
			return Ok(result);
		}

		/// <summary>
		/// Get social by platform name
		/// </summary>
		[HttpGet("ByProfile/{profileId}/Platform/{platformName}")]
		public async Task<IActionResult> GetByPlatformName(int profileId, string platformName)
		{
			var result = await _socialService.GetByPlatformNameAsync(profileId, platformName);
			if (result == null)
				return NotFound($"'{platformName}' platformu bulunamadý.");
			return Ok(result);
		}
	}
}
