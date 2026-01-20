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
		public int ProfileID { get; set; }
		public string SenderName { get; set; } = string.Empty;
		public string SenderEmail { get; set; } = string.Empty;
		public string Subject { get; set; } = string.Empty;
		public string MessageBody { get; set; } = string.Empty;
	}

	public class ContactMessageUpdateDTO
	{
		public bool IsRead { get; set; }
	}
}
