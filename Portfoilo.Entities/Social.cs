using Portfoilo.Entities.Abstract;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Portfoilo.Entities
{
	public class Social : IEntity, IBelongsToProfile
	{
		[Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Primary Key with auto-increment
		public int Id { get; set; }

		[ForeignKey("Profile")]
		public int ProfileID { get; set; }
		// Navigation Property: Bu Social hangi Profile'a ait?
		public Profile? Profile { get; set; }

		public string PlatformName { get; set; } = string.Empty;
		public string Url { get; set; } = string.Empty;
		public string Icon { get; set; } = string.Empty;
	}
}
