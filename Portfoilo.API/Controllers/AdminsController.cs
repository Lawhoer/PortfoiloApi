using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portfoilo.Business.Abstract;
using Portfoilo.Entities.DTOs;

namespace Portfoilo.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	[Authorize]
	public class AdminsController : GenericController<AdminDTO, AdminCreateDTO, AdminUpdateDTO>
	{
		private readonly IAdminService _adminService;

		public AdminsController(IAdminService adminService) : base(adminService)
		{
			_adminService = adminService;
		}

		/// <summary>
		/// Admin girişi - JWT token döner
		/// </summary>
		[HttpPost("Login")]
		[AllowAnonymous]
		public async Task<IActionResult> Login([FromBody] AdminLoginDTO loginDto)
		{
			var response = await _adminService.LoginAsync(loginDto);
			return Ok(response);
		}

		/// <summary>
		/// Admin şifresini değiştir
		/// </summary>
		[HttpPut("{id}/ChangePassword")]
		public async Task<IActionResult> ChangePassword(int id, [FromBody] AdminChangePasswordDTO changePasswordDto)
		{
			await _adminService.ChangePasswordAsync(id, changePasswordDto.CurrentPassword, changePasswordDto.NewPassword);
			return Ok(new { Message = "Şifre başarıyla değiştirildi." });
		}
	}
}
