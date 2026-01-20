namespace Portfoilo.Entities.DTOs
{
	public class SocialDTO
	{
		public int Id { get; set; }
		public int ProfileID { get; set; }
		public string PlatformName { get; set; } = string.Empty;
		public string Url { get; set; } = string.Empty;
		public string Icon { get; set; } = string.Empty;
	}

	public class SocialCreateDTO
	{
		public int ProfileID { get; set; }
		public string PlatformName { get; set; } = string.Empty;
		public string Url { get; set; } = string.Empty;
		public string Icon { get; set; } = string.Empty;
	}

	public class SocialUpdateDTO
	{
		public int ProfileID { get; set; }
		public string PlatformName { get; set; } = string.Empty;
		public string Url { get; set; } = string.Empty;
		public string Icon { get; set; } = string.Empty;
	}
}
