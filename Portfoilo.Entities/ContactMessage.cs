using Portfoilo.Entities.Abstract;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Portfoilo.Entities
{
	public class ContactMessage : IEntity, IBelongsToProfile
	{
		[Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int Id { get; set; }

		[ForeignKey("Profile")]
		public int ProfileID { get; set; }
		// Navigation Property: Bu ContactMessage hangi Profile'a ait?
		public Profile? Profile { get; set; }

		public string SenderName { get; set; } = string.Empty;
		public string SenderEmail { get; set; } = string.Empty;
		public string Subject { get; set; } = string.Empty;
		public string MessageBody { get; set; } = string.Empty;
		public DateTime Created_at { get; set; }
		public bool is_read { get; set; }
	}
}
