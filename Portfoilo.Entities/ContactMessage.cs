using Portfoilo.Entities.Abstract;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Portfoilo.Entities
{
	public class ContactMessage : IEntity , IBelongsToProfile
	{
		[Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Primary Key with auto-increment
		public int Id { get; set; }

		[ForeignKey("Profile")]
		public int ProfileID { get; set; }
		// Navigation Property: Bu ContactMessage hangi Profile'a ait?
		public Profile? Profile { get; set; }

		public string SenderName { get; set; }
		public string SenderEmail { get; set; }
		public string Subject { get; set; }
		public string MessageBody { get; set; }
		public DateTime Created_at { get; set; }
		public bool is_read { get; set; }

	}
}
