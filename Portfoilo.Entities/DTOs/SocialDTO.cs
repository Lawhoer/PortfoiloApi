using System.ComponentModel.DataAnnotations;

namespace Portfoilo.Entities.DTOs
{
	public class SocialDTO
	{
		public int Id { get; set; }
		public int ProfileID { get; set; }
		public string PlatformName { get; set; } = string.Empty;
		public string Url { get; set; } = string.Empty;
		public string Icon { get; set; } = string.Empty;
	}

	public class SocialCreateDTO
	{
		[Required(ErrorMessage = "Profil ID zorunludur.")]
		[Range(1, int.MaxValue, ErrorMessage = "Geçerli bir Profil ID giriniz.")]
		public int ProfileID { get; set; }

		[Required(ErrorMessage = "Platform adý zorunludur.")]
		[MaxLength(50, ErrorMessage = "Platform adý en fazla 50 karakter olabilir.")]
		public string PlatformName { get; set; } = null!;

		[Required(ErrorMessage = "URL zorunludur.")]
		[MaxLength(500, ErrorMessage = "URL en fazla 500 karakter olabilir.")]
		public string Url { get; set; } = null!;

		[MaxLength(100, ErrorMessage = "Ýkon en fazla 100 karakter olabilir.")]
		public string Icon { get; set; } = string.Empty;
	}

	public class SocialUpdateDTO
	{
		[Required(ErrorMessage = "Profil ID zorunludur.")]
		[Range(1, int.MaxValue, ErrorMessage = "Geçerli bir Profil ID giriniz.")]
		public int ProfileID { get; set; }

		[Required(ErrorMessage = "Platform adý zorunludur.")]
		[MaxLength(50, ErrorMessage = "Platform adý en fazla 50 karakter olabilir.")]
		public string PlatformName { get; set; } = null!;

		[Required(ErrorMessage = "URL zorunludur.")]
		[MaxLength(500, ErrorMessage = "URL en fazla 500 karakter olabilir.")]
		public string Url { get; set; } = null!;

		[MaxLength(100, ErrorMessage = "Ýkon en fazla 100 karakter olabilir.")]
		public string Icon { get; set; } = string.Empty;
	}
}
