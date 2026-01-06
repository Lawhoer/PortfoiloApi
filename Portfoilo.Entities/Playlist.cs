using Portfoilo.Entities.Abstract;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Portfoilo.Entities
{
	public class Playlist : IEntity , IBelongsToProfile
	{
		[Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Primary Key with auto-increment
		public int Id { get; set; }

		[ForeignKey("Profile")]
		public int ProfileID { get; set; }
		// Navigation Property: Bu Playlist hangi Profile'a ait?
		public Profile? Profile { get; set; }

		public string SongTitle { get; set; }
		public string FileUrl { get; set; }
		public string Icon { get; set; }
		public bool is_active { get; set; }
		public int DisplayOrder { get; set; } // For ordering multiple career entries
	}
}
