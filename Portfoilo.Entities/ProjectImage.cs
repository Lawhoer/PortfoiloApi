using Portfoilo.Entities.Abstract;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Portfoilo.Entities
{
	public class ProjectImage : IEntity , IBelongsToProject
	{
		[Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Primary Key with auto-increment
		public int Id { get; set; }

		[ForeignKey("Project")]
		public int ProjectID { get; set; }
		// Navigation Property: Bu Image hangi Project'e ait?
		public Project? Project { get; set; }
		public string ImageAltText { get; set; }
		public int DisplayOrder { get; set; }

		public string ImageUrl { get; set; }
	}
}
