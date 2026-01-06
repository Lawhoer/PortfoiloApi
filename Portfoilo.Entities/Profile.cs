using Portfoilo.Entities.Abstract;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Portfoilo.Entities
{
    public class Profile : IEntity
	{
		[Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Primary Key with auto-increment
		public int Id { get; set; }

		public string Fullname { get; set; }
		public string BioShort { get; set; }
		public string BioLong { get; set; }
		public string Email { get; set; }
		public string Phone { get; set; }
		public string Location { get; set; }
		public string AvailabilityStatus { get; set; }
		public string ProfileImage { get; set; }

		
		public ICollection<Career>? Careers { get; set; }
		public ICollection<Stat>? Stats { get; set; }
		public ICollection<Project>? Projects { get; set; }
		public ICollection<Social>? Socials { get; set; }
		public ICollection<Playlist>? Playlists { get; set; }
		public ICollection<ContactMessage>? ContactMessages { get; set; }

	}
}
