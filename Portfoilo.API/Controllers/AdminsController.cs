using Microsoft.AspNetCore.Mvc;
using Portfoilo.Business.Abstract;
using Portfoilo.Entities;

namespace Portfoilo.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class AdminsController : GenericController<Admin>
	{
		private readonly IAdminService _adminService;

		public AdminsController(IAdminService adminService) : base(adminService)
		{
			_adminService = adminService;
		}

		/// <summary>
		/// Change admin password
		/// </summary>
		/// <param name="id"></param>
		/// <param name="newPassword"></param>
		/// <returns></returns>
		[HttpPut("{id}/ChangePassword")]
		public async Task<IActionResult> ChangePassword(int id, [FromBody] string newPassword)
		{
			if (await _adminService.GetByIdAsync(id) != null)
			{
				await _adminService.ChangePassword(id, newPassword);
				return Ok(); // 200 OK
			}
			return NotFound(); // 404 Not Found
		}
	}
}
