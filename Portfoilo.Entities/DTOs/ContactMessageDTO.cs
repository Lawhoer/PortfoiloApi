using System.ComponentModel.DataAnnotations;

namespace Portfoilo.Entities.DTOs
{
	public class ContactMessageDTO
	{
		public int Id { get; set; }
		public int ProfileID { get; set; }
		public string SenderName { get; set; } = string.Empty;
		public string SenderEmail { get; set; } = string.Empty;
		public string Subject { get; set; } = string.Empty;
		public string MessageBody { get; set; } = string.Empty;
		public DateTime CreatedAt { get; set; }
		public bool IsRead { get; set; }
	}

	public class ContactMessageCreateDTO
	{
		[Required(ErrorMessage = "Profil ID zorunludur.")]
		[Range(1, int.MaxValue, ErrorMessage = "Geçerli bir Profil ID giriniz.")]
		public int ProfileID { get; set; }

		[Required(ErrorMessage = "Gönderen adý zorunludur.")]
		[MaxLength(100, ErrorMessage = "Gönderen adý en fazla 100 karakter olabilir.")]
		public string SenderName { get; set; } = null!;

		[Required(ErrorMessage = "E-posta adresi zorunludur.")]
		[EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
		[MaxLength(100, ErrorMessage = "E-posta en fazla 100 karakter olabilir.")]
		public string SenderEmail { get; set; } = null!;

		[Required(ErrorMessage = "Konu zorunludur.")]
		[MaxLength(200, ErrorMessage = "Konu en fazla 200 karakter olabilir.")]
		public string Subject { get; set; } = null!;

		[Required(ErrorMessage = "Mesaj içeriði zorunludur.")]
		[MinLength(10, ErrorMessage = "Mesaj en az 10 karakter olmalýdýr.")]
		[MaxLength(5000, ErrorMessage = "Mesaj en fazla 5000 karakter olabilir.")]
		public string MessageBody { get; set; } = null!;
	}

	public class ContactMessageUpdateDTO
	{
		public bool IsRead { get; set; }
	}
}
