using Portfoilo.Entities.Abstract;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Portfoilo.Entities
{
	public class Playlist : IEntity, IBelongsToProfile
	{
		[Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int Id { get; set; }

		[ForeignKey("Profile")]
		public int ProfileID { get; set; }
		// Navigation Property: Bu Playlist hangi Profile'a ait?
		public Profile? Profile { get; set; }

		public string SongTitle { get; set; } = string.Empty;
		public string FileUrl { get; set; } = string.Empty;
		public string Icon { get; set; } = string.Empty;
		public bool is_active { get; set; }
		public int DisplayOrder { get; set; }
	}
}
