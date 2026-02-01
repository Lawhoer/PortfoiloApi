using System.ComponentModel.DataAnnotations;

namespace Portfoilo.Entities.DTOs
{
	public class AdminDTO
	{
		public int Id { get; set; }
		public string Username { get; set; } = string.Empty;
	}

	public class AdminCreateDTO
	{
		[Required(ErrorMessage = "Kullanýcý adý zorunludur.")]
		[MinLength(3, ErrorMessage = "Kullanýcý adý en az 3 karakter olmalýdýr.")]
		[MaxLength(50, ErrorMessage = "Kullanýcý adý en fazla 50 karakter olabilir.")]
		public string Username { get; set; } = null!;

		[Required(ErrorMessage = "Þifre zorunludur.")]
		[MinLength(6, ErrorMessage = "Þifre en az 6 karakter olmalýdýr.")]
		[MaxLength(100, ErrorMessage = "Þifre en fazla 100 karakter olabilir.")]
		public string Password { get; set; } = null!;
	}

	public class AdminUpdateDTO
	{
		[Required(ErrorMessage = "Kullanýcý adý zorunludur.")]
		[MinLength(3, ErrorMessage = "Kullanýcý adý en az 3 karakter olmalýdýr.")]
		[MaxLength(50, ErrorMessage = "Kullanýcý adý en fazla 50 karakter olabilir.")]
		public string Username { get; set; } = null!;
	}

	public class AdminLoginDTO
	{
		[Required(ErrorMessage = "Kullanýcý adý zorunludur.")]
		public string Username { get; set; } = null!;

		[Required(ErrorMessage = "Þifre zorunludur.")]
		public string Password { get; set; } = null!;
	}

	public class AdminChangePasswordDTO
	{
		[Required(ErrorMessage = "Mevcut þifre zorunludur.")]
		public string CurrentPassword { get; set; } = null!;

		[Required(ErrorMessage = "Yeni þifre zorunludur.")]
		[MinLength(6, ErrorMessage = "Yeni þifre en az 6 karakter olmalýdýr.")]
		[MaxLength(100, ErrorMessage = "Yeni þifre en fazla 100 karakter olabilir.")]
		public string NewPassword { get; set; } = null!;
	}

	/// <summary>
	/// Login iþlemi sonucunda dönen response
	/// </summary>
	public class LoginResponseDTO
	{
		public string Token { get; set; } = string.Empty;
		public DateTime ExpiresAt { get; set; }
		public AdminDTO Admin { get; set; } = null!;
	}
}
