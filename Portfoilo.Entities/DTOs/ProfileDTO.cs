using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portfoilo.Entities.DTOs
{
	public class ProfileDTO
	{
		// profile entitiy sinin dto'su
		public int Id { get; set; }

		public string Fullname { get; set; } = string.Empty;
		public string BioShort { get; set; } = string.Empty;
		public string BioLong { get; set; } = string.Empty;
		public string Email { get; set; } = string.Empty;
		public string Phone { get; set; } = string.Empty;
		public string Location { get; set; } = string.Empty;
		public string AvailabilityStatus { get; set; } = string.Empty;
		public string ProfileImage { get; set; } = string.Empty;
	}

	public class ProfileCreateDTO
	{
		public string Fullname { get; set; } = string.Empty;
		public string BioShort { get; set; } = string.Empty;
		public string BioLong { get; set; } = string.Empty;
		public string Email { get; set; } = string.Empty;
		public string Phone { get; set; } = string.Empty;
		public string Location { get; set; } = string.Empty;
		public string AvailabilityStatus { get; set; } = string.Empty;
		public string ProfileImage { get; set; } = string.Empty;
	}

	public class ProfileUpdateDTO
	{
		public string Fullname { get; set; } = string.Empty;
		public string BioShort { get; set; } = string.Empty;
		public string BioLong { get; set; } = string.Empty;
		public string Email { get; set; } = string.Empty;
		public string Phone { get; set; } = string.Empty;
		public string Location { get; set; } = string.Empty;
		public string AvailabilityStatus { get; set; } = string.Empty;
		public string ProfileImage { get; set; } = string.Empty;
	}

	/// <summary>
	/// Tüm ilişkili entity'leri içeren tam profil DTO'su
	/// </summary>
	public class ProfileFullDTO
	{
		public int Id { get; set; }
		public string Fullname { get; set; } = string.Empty;
		public string BioShort { get; set; } = string.Empty;
		public string BioLong { get; set; } = string.Empty;
		public string Email { get; set; } = string.Empty;
		public string Phone { get; set; } = string.Empty;
		public string Location { get; set; } = string.Empty;
		public string AvailabilityStatus { get; set; } = string.Empty;
		public string ProfileImage { get; set; } = string.Empty;

		public List<CareerDTO> Careers { get; set; } = new List<CareerDTO>();
		public List<StatDTO> Stats { get; set; } = new List<StatDTO>();
		public List<ProjectDTO> Projects { get; set; } = new List<ProjectDTO>();
		public List<SocialDTO> Socials { get; set; } = new List<SocialDTO>();
		public List<PlaylistDTO> Playlists { get; set; } = new List<PlaylistDTO>();
		public List<ContactMessageDTO> ContactMessages { get; set; } = new List<ContactMessageDTO>();
	}
}
