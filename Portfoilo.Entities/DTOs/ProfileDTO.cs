using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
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
		[Required(ErrorMessage = "Ad soyad zorunludur.")]
		[MaxLength(100, ErrorMessage = "Ad soyad en fazla 100 karakter olabilir.")]
		public string Fullname { get; set; } = null!;

		[MaxLength(200, ErrorMessage = "Kısa biyografi en fazla 200 karakter olabilir.")]
		public string BioShort { get; set; } = string.Empty;

		[MaxLength(2000, ErrorMessage = "Uzun biyografi en fazla 2000 karakter olabilir.")]
		public string BioLong { get; set; } = string.Empty;

		[Required(ErrorMessage = "E-posta zorunludur.")]
		[EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
		[MaxLength(100, ErrorMessage = "E-posta en fazla 100 karakter olabilir.")]
		public string Email { get; set; } = null!;

		[MaxLength(20, ErrorMessage = "Telefon numarası en fazla 20 karakter olabilir.")]
		public string Phone { get; set; } = string.Empty;

		[MaxLength(100, ErrorMessage = "Konum en fazla 100 karakter olabilir.")]
		public string Location { get; set; } = string.Empty;

		[MaxLength(50, ErrorMessage = "Durum en fazla 50 karakter olabilir.")]
		public string AvailabilityStatus { get; set; } = string.Empty;

		[MaxLength(500, ErrorMessage = "Profil resmi URL'i en fazla 500 karakter olabilir.")]
		public string ProfileImage { get; set; } = string.Empty;
	}

	public class ProfileUpdateDTO
	{
		[Required(ErrorMessage = "Ad soyad zorunludur.")]
		[MaxLength(100, ErrorMessage = "Ad soyad en fazla 100 karakter olabilir.")]
		public string Fullname { get; set; } = null!;

		[MaxLength(200, ErrorMessage = "Kısa biyografi en fazla 200 karakter olabilir.")]
		public string BioShort { get; set; } = string.Empty;

		[MaxLength(2000, ErrorMessage = "Uzun biyografi en fazla 2000 karakter olabilir.")]
		public string BioLong { get; set; } = string.Empty;

		[Required(ErrorMessage = "E-posta zorunludur.")]
		[EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
		[MaxLength(100, ErrorMessage = "E-posta en fazla 100 karakter olabilir.")]
		public string Email { get; set; } = null!;

		[MaxLength(20, ErrorMessage = "Telefon numarası en fazla 20 karakter olabilir.")]
		public string Phone { get; set; } = string.Empty;

		[MaxLength(100, ErrorMessage = "Konum en fazla 100 karakter olabilir.")]
		public string Location { get; set; } = string.Empty;

		[MaxLength(50, ErrorMessage = "Durum en fazla 50 karakter olabilir.")]
		public string AvailabilityStatus { get; set; } = string.Empty;

		[MaxLength(500, ErrorMessage = "Profil resmi URL'i en fazla 500 karakter olabilir.")]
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

		public List<CareerDTO> Careers { get; set; } = new();
		public List<StatDTO> Stats { get; set; } = new();
		public List<ProjectDTO> Projects { get; set; } = new();
		public List<SocialDTO> Socials { get; set; } = new();
		public List<PlaylistDTO> Playlists { get; set; } = new();
		public List<ContactMessageDTO> ContactMessages { get; set; } = new();
	}
}
