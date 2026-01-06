using Microsoft.AspNetCore.Mvc;
using Portfoilo.Business.Abstract;
using Portfoilo.Entities;

namespace Portfoilo.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class CareersController : GenericController<Career>
	{
		private readonly ICareerService _careerService;

		public CareersController(ICareerService careerService) : base(careerService)
		{
			_careerService = careerService;
		}

		/// <summary>
		/// Get careers by profile ID
		/// </summary>
		[HttpGet("ByProfile/{profileId}")]
		public async Task<IActionResult> GetByProfileId(int profileId)
		{
			var result = await _careerService.GetByProfileIdAsync(profileId);
			return Ok(result);
		}

		/// <summary>
		/// Get careers by profile ID ordered by display order
		/// </summary>
		[HttpGet("ByProfile/{profileId}/Ordered")]
		public async Task<IActionResult> GetByProfileIdOrdered(int profileId)
		{
			var result = await _careerService.GetByProfileIdOrderedAsync(profileId);
			return Ok(result);
		}

		/// <summary>
		/// Get current job by profile ID
		/// </summary>
		[HttpGet("ByProfile/{profileId}/CurrentJob")]
		public async Task<IActionResult> GetCurrentJob(int profileId)
		{
			var result = await _careerService.GetCurrentJobAsync(profileId);
			if (result == null)
				return NotFound("Mevcut iþ bulunamadý.");
			return Ok(result);
		}
	}
}
