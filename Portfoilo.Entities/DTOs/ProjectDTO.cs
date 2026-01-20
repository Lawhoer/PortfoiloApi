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
		public List<ProjectImageDTO> ProjectImages { get; set; } = new List<ProjectImageDTO>();
	}

	public class ProjectCreateDTO
	{
		public int ProfileID { get; set; }
		public string Title { get; set; } = string.Empty;
		public string Description { get; set; } = string.Empty;
		public string ProjectUrl { get; set; } = string.Empty;
		public string Created_at { get; set; } = string.Empty;
		public int DisplayOrder { get; set; }
	}

	public class ProjectUpdateDTO
	{
		public int ProfileID { get; set; }
		public string Title { get; set; } = string.Empty;
		public string Description { get; set; } = string.Empty;
		public string ProjectUrl { get; set; } = string.Empty;
		public string Created_at { get; set; } = string.Empty;
		public int DisplayOrder { get; set; }
	}
}
