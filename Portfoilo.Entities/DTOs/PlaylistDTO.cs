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
		public int ProfileID { get; set; }
		public string SongTitle { get; set; } = string.Empty;
		public string FileUrl { get; set; } = string.Empty;
		public string Icon { get; set; } = string.Empty;
		public bool IsActive { get; set; }
		public int DisplayOrder { get; set; }
	}

	public class PlaylistUpdateDTO
	{
		public int ProfileID { get; set; }
		public string SongTitle { get; set; } = string.Empty;
		public string FileUrl { get; set; } = string.Empty;
		public string Icon { get; set; } = string.Empty;
		public bool IsActive { get; set; }
		public int DisplayOrder { get; set; }
	}
}
