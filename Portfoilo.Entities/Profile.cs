using Portfoilo.Entities.Abstract;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Portfoilo.Entities
{
    public class Profile : IEntity
	{
		[Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Primary Key with auto-increment
		public int Id { get; set; }

		public string Fullname { get; set; } = string.Empty;
		public string BioShort { get; set; } = string.Empty;
		public string BioLong { get; set; } = string.Empty;
		public string Email { get; set; } = string.Empty;
		public string Phone { get; set; } = string.Empty;
		public string Location { get; set; } = string.Empty;
		public string AvailabilityStatus { get; set; } = string.Empty;
		public string ProfileImage { get; set; } = string.Empty;

		public ICollection<Career> Careers { get; set; } = new List<Career>();
		public ICollection<Stat> Stats { get; set; } = new List<Stat>();
		public ICollection<Project> Projects { get; set; } = new List<Project>();
		public ICollection<Social> Socials { get; set; } = new List<Social>();
		public ICollection<Playlist> Playlists { get; set; } = new List<Playlist>();
		public ICollection<ContactMessage> ContactMessages { get; set; } = new List<ContactMessage>();
	}
}
