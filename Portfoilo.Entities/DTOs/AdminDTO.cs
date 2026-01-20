namespace Portfoilo.Entities.DTOs
{
	public class AdminDTO
	{
		public int Id { get; set; }
		public string Username { get; set; } = string.Empty;
	}

	public class AdminCreateDTO
	{
		public string Username { get; set; } = string.Empty;
		public string Password { get; set; } = string.Empty;
	}

	public class AdminUpdateDTO
	{
		public string Username { get; set; } = string.Empty;
	}

	public class AdminLoginDTO
	{
		public string Username { get; set; } = string.Empty;
		public string Password { get; set; } = string.Empty;
	}

	public class AdminChangePasswordDTO
	{
		public string CurrentPassword { get; set; } = string.Empty;
		public string NewPassword { get; set; } = string.Empty;
	}
}
