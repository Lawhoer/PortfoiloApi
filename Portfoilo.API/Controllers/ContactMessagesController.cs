using Microsoft.AspNetCore.Authorization;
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
		/// Get all messages (Admin only)
		/// </summary>
		[Authorize]
		public override Task<IActionResult> GetAll() => base.GetAll();

		/// <summary>
		/// Get message by ID (Admin only)
		/// </summary>
		[Authorize]
		public override Task<IActionResult> GetById(int id) => base.GetById(id);

		/// <summary>
		/// Send a contact message (Public - used by the contact form)
		/// </summary>
		[AllowAnonymous]
		public override Task<IActionResult> Add([FromBody] ContactMessageCreateDTO createDto) => base.Add(createDto);

		/// <summary>
		/// Get messages by profile ID (Admin only)
		/// </summary>
		[HttpGet("ByProfile/{profileId}")]
		[Authorize]
		public async Task<IActionResult> GetByProfileId(int profileId)
		{
			var result = await _contactMessageService.GetByProfileIdAsync(profileId);
			return Ok(result);
		}

		/// <summary>
		/// Get unread messages by profile ID (Admin only)
		/// </summary>
		[HttpGet("ByProfile/{profileId}/Unread")]
		[Authorize]
		public async Task<IActionResult> GetUnreadMessages(int profileId)
		{
			var result = await _contactMessageService.GetUnreadMessagesAsync(profileId);
			return Ok(result);
		}

		/// <summary>
		/// Get unread message count by profile ID (Admin only)
		/// </summary>
		[HttpGet("ByProfile/{profileId}/UnreadCount")]
		[Authorize]
		public async Task<IActionResult> GetUnreadCount(int profileId)
		{
			var result = await _contactMessageService.GetUnreadCountAsync(profileId);
			return Ok(new { count = result });
		}

		/// <summary>
		/// Mark message as read (Admin only)
		/// </summary>
		[HttpPut("{id}/MarkAsRead")]
		[Authorize]
		public async Task<IActionResult> MarkAsRead(int id)
		{
			await _contactMessageService.MarkAsReadAsync(id);
			return Ok(new { Message = "Mesaj okundu olarak iþaretlendi." });
		}

		/// <summary>
		/// Get recent messages by profile ID (Admin only)
		/// </summary>
		[HttpGet("ByProfile/{profileId}/Recent/{count}")]
		[Authorize]
		public async Task<IActionResult> GetRecentMessages(int profileId, int count)
		{
			var result = await _contactMessageService.GetRecentMessagesAsync(profileId, count);
			return Ok(result);
		}
	}
}
