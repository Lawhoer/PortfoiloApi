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
		[HttpPost("login")]
		[AllowAnonymous]
		public async Task<IActionResult> Login([FromBody] AdminLoginDTO loginDto)
		{
			var response = await _adminService.LoginAsync(loginDto);
			return Ok(response);
		}

		/// <summary>
		/// Yeni admin oluşturur. Hiç admin yoksa (ilk kurulum) herkese açıktır, sonrasında giriş gerektirir.
		/// </summary>
		[HttpPost("register")]
		[AllowAnonymous]
		public async Task<IActionResult> Register([FromBody] AdminCreateDTO createDto)
		{
			var isAuthenticated = User.Identity?.IsAuthenticated == true;
			if (!isAuthenticated && (await _adminService.GetAllAsync()).Any())
				return Unauthorized(new { Message = "Yeni admin eklemek için giriş yapmalısınız." });

			var admin = await _adminService.AddAsync(createDto);
			return CreatedAtAction(nameof(GetById), new { id = admin.Id }, admin);
		}

		/// <summary>
		/// Admin şifresini değiştirir
		/// </summary>
		[HttpPut("{id}/change-password")]
		public async Task<IActionResult> ChangePassword(int id, [FromBody] AdminChangePasswordDTO changePasswordDto)
		{
			await _adminService.ChangePasswordAsync(id, changePasswordDto.CurrentPassword, changePasswordDto.NewPassword);
			return Ok(new { Message = "Şifre başarıyla değiştirildi." });
		}
	}
}
