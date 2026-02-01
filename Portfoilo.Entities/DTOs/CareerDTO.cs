using System.ComponentModel.DataAnnotations;

namespace Portfoilo.Entities.DTOs
{
	public class CareerDTO
	{
		public int Id { get; set; }
		public int ProfileID { get; set; }
		public string JobTitle { get; set; } = string.Empty;
		public string CompanyName { get; set; } = string.Empty;
		public DateTime StartDate { get; set; }
		public DateTime? EndDate { get; set; }
		public string Description { get; set; } = string.Empty;
		public int DisplayOrder { get; set; }
	}

	public class CareerCreateDTO
	{
		[Required(ErrorMessage = "Profil ID zorunludur.")]
		[Range(1, int.MaxValue, ErrorMessage = "Geçerli bir Profil ID giriniz.")]
		public int ProfileID { get; set; }

		[Required(ErrorMessage = "Ýþ unvaný zorunludur.")]
		[MaxLength(100, ErrorMessage = "Ýþ unvaný en fazla 100 karakter olabilir.")]
		public string JobTitle { get; set; } = null!;

		[Required(ErrorMessage = "Þirket adý zorunludur.")]
		[MaxLength(100, ErrorMessage = "Þirket adý en fazla 100 karakter olabilir.")]
		public string CompanyName { get; set; } = null!;

		[Required(ErrorMessage = "Baþlangýç tarihi zorunludur.")]
		public DateTime StartDate { get; set; }

		public DateTime? EndDate { get; set; }

		[MaxLength(1000, ErrorMessage = "Açýklama en fazla 1000 karakter olabilir.")]
		public string Description { get; set; } = string.Empty;

		public int DisplayOrder { get; set; }
	}

	public class CareerUpdateDTO
	{
		[Required(ErrorMessage = "Profil ID zorunludur.")]
		[Range(1, int.MaxValue, ErrorMessage = "Geçerli bir Profil ID giriniz.")]
		public int ProfileID { get; set; }

		[Required(ErrorMessage = "Ýþ unvaný zorunludur.")]
		[MaxLength(100, ErrorMessage = "Ýþ unvaný en fazla 100 karakter olabilir.")]
		public string JobTitle { get; set; } = null!;

		[Required(ErrorMessage = "Þirket adý zorunludur.")]
		[MaxLength(100, ErrorMessage = "Þirket adý en fazla 100 karakter olabilir.")]
		public string CompanyName { get; set; } = null!;

		[Required(ErrorMessage = "Baþlangýç tarihi zorunludur.")]
		public DateTime StartDate { get; set; }

		public DateTime? EndDate { get; set; }

		[MaxLength(1000, ErrorMessage = "Açýklama en fazla 1000 karakter olabilir.")]
		public string Description { get; set; } = string.Empty;

		public int DisplayOrder { get; set; }
	}
}
