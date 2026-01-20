namespace Portfoilo.Entities.DTOs
{
	public class StatDTO
	{
		public int Id { get; set; }
		public int ProfileID { get; set; }
		public string Title { get; set; } = string.Empty;
		public string Value { get; set; } = string.Empty;
		public int DisplayOrder { get; set; }
	}

	public class StatCreateDTO
	{
		public int ProfileID { get; set; }
		public string Title { get; set; } = string.Empty;
		public string Value { get; set; } = string.Empty;
		public int DisplayOrder { get; set; }
	}

	public class StatUpdateDTO
	{
		public int ProfileID { get; set; }
		public string Title { get; set; } = string.Empty;
		public string Value { get; set; } = string.Empty;
		public int DisplayOrder { get; set; }
	}
}
