using Microsoft.EntityFrameworkCore;
using Portfoilo.Business.Abstract;
using Portfoilo.Business.Concrete;
using Portfoilo.Business.Mapping;
using Portfoilo.DataAccess;
using Portfoilo.DataAccess.Abstract;
using Portfoilo.DataAccess.Contrete;

namespace Portfoilo.API.Extensions
{
	/// <summary>
	/// Dependency Injection servis kayýtlarý için extension metodlarý
	/// </summary>
	public static class DependencyInjectionExtensions
	{
		/// <summary>
		/// Veritabaný baðlantýsýný (DbContext) DI container'a ekler
		/// </summary>
		public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
		{
			services.AddDbContext<PortfoiloDbContext>(options =>
				options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

			return services;
		}

		/// <summary>
		/// AutoMapper profilini DI container'a ekler
		/// </summary>
		public static IServiceCollection AddAutoMapperProfiles(this IServiceCollection services)
		{
			services.AddAutoMapper(typeof(MappingProfile));
			return services;
		}

		/// <summary>
		/// DataAccess katmaný repository'lerini DI container'a ekler
		/// </summary>
		public static IServiceCollection AddRepositories(this IServiceCollection services)
		{
			services.AddScoped<IAdminRepository, AdminRepository>();
			services.AddScoped<IProfileRepository, ProfileRepository>();
			services.AddScoped<ICareerRepository, CareerRepository>();
			services.AddScoped<IProjectRepository, ProjectRepository>();
			services.AddScoped<IProjectImageRepository, ProjectImageRepository>();
			services.AddScoped<IStatRepository, StatRepository>();
			services.AddScoped<ISocialRepository, SocialRepository>();
			services.AddScoped<IPlaylistRepository, PlaylistRepository>();
			services.AddScoped<IContactMessageRepository, ContactMessageRepository>();

			return services;
		}

		/// <summary>
		/// Business katmaný servislerini DI container'a ekler
		/// </summary>
		public static IServiceCollection AddBusinessServices(this IServiceCollection services)
		{
			services.AddSingleton<IPasswordHasher, PasswordHasher>();
			services.AddScoped<IJwtService, JwtManager>();
			services.AddScoped<IAdminService, AdminManager>();
			services.AddScoped<IProfileService, ProfileManager>();
			services.AddScoped<ICareerService, CareerManager>();
			services.AddScoped<IProjectService, ProjectManager>();
			services.AddScoped<IProjectImageService, ProjectImageManager>();
			services.AddScoped<IStatService, StatManager>();
			services.AddScoped<ISocialService, SocialManager>();
			services.AddScoped<IPlaylistService, PlaylistManager>();
			services.AddScoped<IContactMessageService, ContactMessageManager>();

			return services;
		}

		/// <summary>
		/// Tüm uygulama servislerini tek seferde DI container'a ekler
		/// </summary>
		public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
		{
			services.AddDatabase(configuration);
			services.AddAutoMapperProfiles();
			services.AddRepositories();
			services.AddBusinessServices();

			return services;
		}
	}
}
