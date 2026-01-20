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
		public int ProjectID { get; set; }
		public string ImageUrl { get; set; } = string.Empty;
		public string ImageAltText { get; set; } = string.Empty;
		public int DisplayOrder { get; set; }
	}

	public class ProjectImageUpdateDTO
	{
		public int ProjectID { get; set; }
		public string ImageUrl { get; set; } = string.Empty;
		public string ImageAltText { get; set; } = string.Empty;
		public int DisplayOrder { get; set; }
	}
}
