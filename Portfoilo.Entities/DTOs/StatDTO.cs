using System.ComponentModel.DataAnnotations;

namespace Portfoilo.Entities.DTOs
{
	public class StatDTO
	{
		public int Id { get; set; }
		public int ProfileID { get; set; }
		public string Title { get; set; } = string.Empty;
		public string Value { get; set; } = string.Empty;
		public int DisplayOrder { get; set; }
	}

	public class StatCreateDTO
	{
		[Required(ErrorMessage = "Profil ID zorunludur.")]
		[Range(1, int.MaxValue, ErrorMessage = "Geçerli bir Profil ID giriniz.")]
		public int ProfileID { get; set; }

		[Required(ErrorMessage = "Baþlýk zorunludur.")]
		[MaxLength(100, ErrorMessage = "Baþlýk en fazla 100 karakter olabilir.")]
		public string Title { get; set; } = null!;

		[Required(ErrorMessage = "Deðer zorunludur.")]
		[MaxLength(50, ErrorMessage = "Deðer en fazla 50 karakter olabilir.")]
		public string Value { get; set; } = null!;

		public int DisplayOrder { get; set; }
	}

	public class StatUpdateDTO
	{
		[Required(ErrorMessage = "Profil ID zorunludur.")]
		[Range(1, int.MaxValue, ErrorMessage = "Geçerli bir Profil ID giriniz.")]
		public int ProfileID { get; set; }

		[Required(ErrorMessage = "Baþlýk zorunludur.")]
		[MaxLength(100, ErrorMessage = "Baþlýk en fazla 100 karakter olabilir.")]
		public string Title { get; set; } = null!;

		[Required(ErrorMessage = "Deðer zorunludur.")]
		[MaxLength(50, ErrorMessage = "Deðer en fazla 50 karakter olabilir.")]
		public string Value { get; set; } = null!;

		public int DisplayOrder { get; set; }
	}
}
