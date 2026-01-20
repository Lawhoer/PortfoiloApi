using Microsoft.AspNetCore.Mvc;
using Portfoilo.Business.Abstract;
using Portfoilo.Entities.DTOs;

namespace Portfoilo.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class ContactMessagesController : GenericController<ContactMessageDTO, ContactMessageCreateDTO, ContactMessageUpdateDTO>
	{
		private readonly IContactMessageService _contactMessageService;

		public ContactMessagesController(IContactMessageService contactMessageService) : base(contactMessageService)
		{
			_contactMessageService = contactMessageService;
		}

		/// <summary>
		/// Get messages by profile ID
		/// </summary>
		[HttpGet("ByProfile/{profileId}")]
		public async Task<IActionResult> GetByProfileId(int profileId)
		{
			var result = await _contactMessageService.GetByProfileIdAsync(profileId);
			return Ok(result);
		}

		/// <summary>
		/// Get unread messages by profile ID
		/// </summary>
		[HttpGet("ByProfile/{profileId}/Unread")]
		public async Task<IActionResult> GetUnreadMessages(int profileId)
		{
			var result = await _contactMessageService.GetUnreadMessagesAsync(profileId);
			return Ok(result);
		}

		/// <summary>
		/// Get unread message count by profile ID
		/// </summary>
		[HttpGet("ByProfile/{profileId}/UnreadCount")]
		public async Task<IActionResult> GetUnreadCount(int profileId)
		{
			var result = await _contactMessageService.GetUnreadCountAsync(profileId);
			return Ok(new { count = result });
		}

		/// <summary>
		/// Mark message as read
		/// </summary>
		[HttpPut("{id}/MarkAsRead")]
		public async Task<IActionResult> MarkAsRead(int id)
		{
			await _contactMessageService.MarkAsReadAsync(id);
			return Ok();
		}

		/// <summary>
		/// Get recent messages by profile ID
		/// </summary>
		[HttpGet("ByProfile/{profileId}/Recent/{count}")]
		public async Task<IActionResult> GetRecentMessages(int profileId, int count)
		{
			var result = await _contactMessageService.GetRecentMessagesAsync(profileId, count);
			return Ok(result);
		}
	}
}
