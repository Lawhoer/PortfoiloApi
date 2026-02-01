using System.ComponentModel.DataAnnotations;

namespace Portfoilo.Entities.DTOs
{
	public class ProjectImageDTO
	{
		public int Id { get; set; }
		public int ProjectID { get; set; }
		public string ImageUrl { get; set; } = string.Empty;
		public string ImageAltText { get; set; } = string.Empty;
		public int DisplayOrder { get; set; }
	}

	public class ProjectImageCreateDTO
	{
		[Required(ErrorMessage = "Proje ID zorunludur.")]
		[Range(1, int.MaxValue, ErrorMessage = "Geçerli bir Proje ID giriniz.")]
		public int ProjectID { get; set; }

		[Required(ErrorMessage = "Resim URL'i zorunludur.")]
		[MaxLength(500, ErrorMessage = "Resim URL'i en fazla 500 karakter olabilir.")]
		public string ImageUrl { get; set; } = null!;

		[MaxLength(200, ErrorMessage = "Alt metin en fazla 200 karakter olabilir.")]
		public string ImageAltText { get; set; } = string.Empty;

		public int DisplayOrder { get; set; }
	}

	public class ProjectImageUpdateDTO
	{
		[Required(ErrorMessage = "Proje ID zorunludur.")]
		[Range(1, int.MaxValue, ErrorMessage = "Geçerli bir Proje ID giriniz.")]
		public int ProjectID { get; set; }

		[Required(ErrorMessage = "Resim URL'i zorunludur.")]
		[MaxLength(500, ErrorMessage = "Resim URL'i en fazla 500 karakter olabilir.")]
		public string ImageUrl { get; set; } = null!;

		[MaxLength(200, ErrorMessage = "Alt metin en fazla 200 karakter olabilir.")]
		public string ImageAltText { get; set; } = string.Empty;

		public int DisplayOrder { get; set; }
	}
}
