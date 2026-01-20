using Microsoft.AspNetCore.Mvc;
using Portfoilo.Business.Abstract;
using Portfoilo.Entities.DTOs;

namespace Portfoilo.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class StatsController : GenericController<StatDTO, StatCreateDTO, StatUpdateDTO>
	{
		private readonly IStatService _statService;

		public StatsController(IStatService statService) : base(statService)
		{
			_statService = statService;
		}

		/// <summary>
		/// Get stats by profile ID
		/// </summary>
		[HttpGet("ByProfile/{profileId}")]
		public async Task<IActionResult> GetByProfileId(int profileId)
		{
			var result = await _statService.GetByProfileIdAsync(profileId);
			return Ok(result);
		}

		/// <summary>
		/// Get stats by profile ID ordered by display order
		/// </summary>
		[HttpGet("ByProfile/{profileId}/Ordered")]
		public async Task<IActionResult> GetByProfileIdOrdered(int profileId)
		{
			var result = await _statService.GetByProfileIdOrderedAsync(profileId);
			return Ok(result);
		}
	}
}
