using Portfoilo.Entities;
using Portfoilo.Entities.DTOs;

namespace Portfoilo.Business.Mapping
{
	public class MappingProfile : AutoMapper.Profile
	{
		public MappingProfile()
		{
			// Profile Mapping
			CreateMap<Entities.Profile, ProfileDTO>();
			CreateMap<ProfileCreateDTO, Entities.Profile>();
			CreateMap<ProfileUpdateDTO, Entities.Profile>();
			CreateMap<Entities.Profile, ProfileFullDTO>()
				.ForMember(dest => dest.Careers, opt => opt.MapFrom(src => src.Careers))
				.ForMember(dest => dest.Stats, opt => opt.MapFrom(src => src.Stats))
				.ForMember(dest => dest.Projects, opt => opt.MapFrom(src => src.Projects))
				.ForMember(dest => dest.Socials, opt => opt.MapFrom(src => src.Socials))
				.ForMember(dest => dest.Playlists, opt => opt.MapFrom(src => src.Playlists))
				.ForMember(dest => dest.ContactMessages, opt => opt.MapFrom(src => src.ContactMessages));

			// Career Mapping
			CreateMap<Career, CareerDTO>();
			CreateMap<CareerCreateDTO, Career>();
			CreateMap<CareerUpdateDTO, Career>();

			// Social Mapping
			CreateMap<Social, SocialDTO>();
			CreateMap<SocialCreateDTO, Social>();
			CreateMap<SocialUpdateDTO, Social>();

			// Project Mapping
			CreateMap<Project, ProjectDTO>()
				.ForMember(dest => dest.ProjectImages, opt => opt.MapFrom(src => src.ProjectImages));
			CreateMap<ProjectCreateDTO, Project>();
			CreateMap<ProjectUpdateDTO, Project>();

			// ProjectImage Mapping
			CreateMap<ProjectImage, ProjectImageDTO>();
			CreateMap<ProjectImageCreateDTO, ProjectImage>();
			CreateMap<ProjectImageUpdateDTO, ProjectImage>();

			// Admin Mapping
			CreateMap<Admin, AdminDTO>();
			CreateMap<AdminCreateDTO, Admin>();
			CreateMap<AdminUpdateDTO, Admin>();

			// Stat Mapping
			CreateMap<Stat, StatDTO>();
			CreateMap<StatCreateDTO, Stat>();
			CreateMap<StatUpdateDTO, Stat>();

			// Playlist Mapping
			CreateMap<Playlist, PlaylistDTO>();
			CreateMap<PlaylistCreateDTO, Playlist>();
			CreateMap<PlaylistUpdateDTO, Playlist>();

			// ContactMessage Mapping
			CreateMap<ContactMessage, ContactMessageDTO>()
				.ForMember(dest => dest.IsRead, opt => opt.MapFrom(src => src.is_read))
				.ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.Created_at));
			CreateMap<ContactMessageCreateDTO, ContactMessage>();
			CreateMap<ContactMessageUpdateDTO, ContactMessage>()
				.ForMember(dest => dest.is_read, opt => opt.MapFrom(src => src.IsRead));

			// UploadedFile Mapping
			CreateMap<UploadedFile, UploadedFileDTO>()
				.ForMember(dest => dest.FileCategory, opt => opt.MapFrom(src => src.FileCategory.ToString()));

			// PageEvent Mapping
			CreateMap<PageEvent, PageEventDTO>()
				.ForMember(dest => dest.EventType, opt => opt.MapFrom(src => src.EventType.ToString()));
			CreateMap<PageEventCreateDTO, PageEvent>();
		}
	}
}
