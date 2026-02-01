using System.ComponentModel.DataAnnotations;

namespace Portfoilo.Entities.DTOs
{
	public class PlaylistDTO
	{
		public int Id { get; set; }
		public int ProfileID { get; set; }
		public string SongTitle { get; set; } = string.Empty;
		public string FileUrl { get; set; } = string.Empty;
		public string Icon { get; set; } = string.Empty;
		public bool IsActive { get; set; }
		public int DisplayOrder { get; set; }
	}

	public class PlaylistCreateDTO
	{
		[Required(ErrorMessage = "Profil ID zorunludur.")]
		[Range(1, int.MaxValue, ErrorMessage = "Geçerli bir Profil ID giriniz.")]
		public int ProfileID { get; set; }

		[Required(ErrorMessage = "Þarký baþlýðý zorunludur.")]
		[MaxLength(200, ErrorMessage = "Þarký baþlýðý en fazla 200 karakter olabilir.")]
		public string SongTitle { get; set; } = null!;

		[Required(ErrorMessage = "Dosya URL'i zorunludur.")]
		[MaxLength(500, ErrorMessage = "Dosya URL'i en fazla 500 karakter olabilir.")]
		public string FileUrl { get; set; } = null!;

		[MaxLength(100, ErrorMessage = "Ýkon en fazla 100 karakter olabilir.")]
		public string Icon { get; set; } = string.Empty;

		public bool IsActive { get; set; } = true;

		public int DisplayOrder { get; set; }
	}

	public class PlaylistUpdateDTO
	{
		[Required(ErrorMessage = "Profil ID zorunludur.")]
		[Range(1, int.MaxValue, ErrorMessage = "Geçerli bir Profil ID giriniz.")]
		public int ProfileID { get; set; }

		[Required(ErrorMessage = "Þarký baþlýðý zorunludur.")]
		[MaxLength(200, ErrorMessage = "Þarký baþlýðý en fazla 200 karakter olabilir.")]
		public string SongTitle { get; set; } = null!;

		[Required(ErrorMessage = "Dosya URL'i zorunludur.")]
		[MaxLength(500, ErrorMessage = "Dosya URL'i en fazla 500 karakter olabilir.")]
		public string FileUrl { get; set; } = null!;

		[MaxLength(100, ErrorMessage = "Ýkon en fazla 100 karakter olabilir.")]
		public string Icon { get; set; } = string.Empty;

		public bool IsActive { get; set; }

		public int DisplayOrder { get; set; }
	}
}
