using System.ComponentModel.DataAnnotations;

namespace Portfoilo.Entities.DTOs
{
	public class ProjectDTO
	{
		public int Id { get; set; }
		public int ProfileID { get; set; }
		public string Title { get; set; } = string.Empty;
		public string Description { get; set; } = string.Empty;
		public string ProjectUrl { get; set; } = string.Empty;
		public string Created_at { get; set; } = string.Empty;
		public int DisplayOrder { get; set; }
		public bool IsPublished { get; set; }
		public List<ProjectImageDTO> ProjectImages { get; set; } = new();
	}

	public class ProjectCreateDTO
	{
		[Required(ErrorMessage = "Profil ID zorunludur.")]
		[Range(1, int.MaxValue, ErrorMessage = "Ge�erli bir Profil ID giriniz.")]
		public int ProfileID { get; set; }

		[Required(ErrorMessage = "Proje ba�l��� zorunludur.")]
		[MaxLength(200, ErrorMessage = "Proje ba�l��� en fazla 200 karakter olabilir.")]
		public string Title { get; set; } = null!;

		[MaxLength(2000, ErrorMessage = "A��klama en fazla 2000 karakter olabilir.")]
		public string Description { get; set; } = string.Empty;

		[MaxLength(500, ErrorMessage = "Proje URL'i en fazla 500 karakter olabilir.")]
		public string ProjectUrl { get; set; } = string.Empty;

		public string Created_at { get; set; } = string.Empty;

		public int DisplayOrder { get; set; }
		public bool IsPublished { get; set; } = false;
	}

	public class ProjectUpdateDTO
	{
		[Required(ErrorMessage = "Profil ID zorunludur.")]
		[Range(1, int.MaxValue, ErrorMessage = "Ge�erli bir Profil ID giriniz.")]
		public int ProfileID { get; set; }

		[Required(ErrorMessage = "Proje ba�l��� zorunludur.")]
		[MaxLength(200, ErrorMessage = "Proje ba�l��� en fazla 200 karakter olabilir.")]
		public string Title { get; set; } = null!;

		[MaxLength(2000, ErrorMessage = "A��klama en fazla 2000 karakter olabilir.")]
		public string Description { get; set; } = string.Empty;

		[MaxLength(500, ErrorMessage = "Proje URL'i en fazla 500 karakter olabilir.")]
		public string ProjectUrl { get; set; } = string.Empty;

		public string Created_at { get; set; } = string.Empty;

		public int DisplayOrder { get; set; }
		public bool IsPublished { get; set; } = false;
	}
}
