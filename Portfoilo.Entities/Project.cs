using Portfoilo.Entities.Abstract;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Portfoilo.Entities
{
	public class Project : IEntity , IBelongsToProfile
	{
		[Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Primary Key with auto-increment
		public int Id { get; set; }


		[ForeignKey("Profile")]
		public int ProfileID { get; set; }
		// Navigation Property: Bu Career hangi Profile'a ait?
		public Profile? Profile { get; set; }

		public string Title { get; set; } = string.Empty;
		public string Description { get; set; } = string.Empty;
		public string ProjectUrl { get; set; } = string.Empty;
		public string Created_at { get; set; } = string.Empty;
		public int DisplayOrder { get; set; } // For ordering multiple career entries
		public bool IsPublished { get; set; } = false;

		public ICollection<ProjectImage> ProjectImages { get; set; } = new List<ProjectImage>();

	}
}
