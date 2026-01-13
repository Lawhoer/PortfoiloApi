using Portfoilo.Entities.Abstract;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Portfoilo.Entities
{
	public class Career : IEntity , IBelongsToProfile
	{
		[Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Primary Key with auto-increment
		public int Id { get; set; }


		[ForeignKey("Profile")]
		public int ProfileID { get; set; }
		// Navigation Property: Bu Career hangi Profile'a ait?
		public Profile? Profile { get; set; }


		public string JobTitle { get; set; } = string.Empty;
		public string CompanyName { get; set; } = string.Empty;
		public DateTime StartDate { get; set; }
		public DateTime? EndDate { get; set; } // Nullable for current jobs
		public string Description { get; set; } = string.Empty;
		public int DisplayOrder { get; set; } // For ordering multiple career entries
	}
}
