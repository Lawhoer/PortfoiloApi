using Microsoft.AspNetCore.Mvc;
using Portfoilo.Business.Abstract;
using Portfoilo.Entities.DTOs;

namespace Portfoilo.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class PlaylistsController : GenericController<PlaylistDTO, PlaylistCreateDTO, PlaylistUpdateDTO>
	{
		private readonly IPlaylistService _playlistService;

		public PlaylistsController(IPlaylistService playlistService) : base(playlistService)
		{
			_playlistService = playlistService;
		}

		/// <summary>
		/// Get playlists by profile ID
		/// </summary>
		[HttpGet("ByProfile/{profileId}")]
		public async Task<IActionResult> GetByProfileId(int profileId)
		{
			var result = await _playlistService.GetByProfileIdAsync(profileId);
			return Ok(result);
		}

		/// <summary>
		/// Get active playlists by profile ID
		/// </summary>
		[HttpGet("ByProfile/{profileId}/Active")]
		public async Task<IActionResult> GetActiveByProfileId(int profileId)
		{
			var result = await _playlistService.GetActiveByProfileIdAsync(profileId);
			return Ok(result);
		}

		/// <summary>
		/// Get playlists by profile ID ordered by display order
		/// </summary>
		[HttpGet("ByProfile/{profileId}/Ordered")]
		public async Task<IActionResult> GetByProfileIdOrdered(int profileId)
		{
			var result = await _playlistService.GetByProfileIdOrderedAsync(profileId);
			return Ok(result);
		}
	}
}
