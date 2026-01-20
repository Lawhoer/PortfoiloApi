using Portfoilo.Entities.Abstract;

namespace Portfoilo.Entities.DTOs
{
	// Response DTO - API'den dönen veri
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

	// Create DTO - Yeni kayýt için (Id YOK)
	public class CareerCreateDTO
	{
		public int ProfileID { get; set; }
		public string JobTitle { get; set; } = string.Empty;
		public string CompanyName { get; set; } = string.Empty;
		public DateTime StartDate { get; set; }
		public DateTime? EndDate { get; set; }
		public string Description { get; set; } = string.Empty;
		public int DisplayOrder { get; set; }
	}

	// Update DTO - Güncelleme için (Id YOK - URL'den alýnýr)
	public class CareerUpdateDTO
	{
		public int ProfileID { get; set; }
		public string JobTitle { get; set; } = string.Empty;
		public string CompanyName { get; set; } = string.Empty;
		public DateTime StartDate { get; set; }
		public DateTime? EndDate { get; set; }
		public string Description { get; set; } = string.Empty;
		public int DisplayOrder { get; set; }
	}
}
