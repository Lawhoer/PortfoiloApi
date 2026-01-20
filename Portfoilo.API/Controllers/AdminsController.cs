using Microsoft.AspNetCore.Mvc;
using Portfoilo.Business.Abstract;
using Portfoilo.Entities.DTOs;

namespace Portfoilo.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class AdminsController : GenericController<AdminDTO, AdminCreateDTO, AdminUpdateDTO>
	{
		private readonly IAdminService _adminService;

		public AdminsController(IAdminService adminService) : base(adminService)
		{
			_adminService = adminService;
		}

		/// <summary>
		/// Change admin password
		/// </summary>
		[HttpPut("{id}/ChangePassword")]
		public async Task<IActionResult> ChangePassword(int id, [FromBody] AdminChangePasswordDTO changePasswordDto)
		{
			await _adminService.ChangePassword(id, changePasswordDto.CurrentPassword, changePasswordDto.NewPassword);
			return Ok();
		}
	}
}
