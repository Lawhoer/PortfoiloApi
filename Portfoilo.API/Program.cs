// Uygulamanýn temelini atar. Ayarlar (appsettings.json), loglama ve çevre deðiþkenlerini yükler.
using Microsoft.EntityFrameworkCore;
using Portfoilo.API.Extensions;
using Portfoilo.API.Middlewares;
using Portfoilo.Business.Abstract;
using Portfoilo.Business.Concrete;
using Portfoilo.Business.Mapping;
using Portfoilo.DataAccess;
using Portfoilo.DataAccess.Abstract;
using Portfoilo.DataAccess.Contrete;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// 1. Veritabaný Baðlantýsý (DbContext)
// ConnectionString ismini appsettings.json dosyanla ayný yapmalýsýn.
builder.Services.AddDbContext<PortfoiloDbContext>(options =>
	options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. JWT Authentication (Extension Method)
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddScoped<IJwtService, JwtManager>();

// 3. AutoMapper Kaydý
builder.Services.AddAutoMapper(typeof(MappingProfile));

// 4. DataAccess Katmaný Kaydý
builder.Services.AddScoped<IAdminRepository, AdminRepository>();
builder.Services.AddScoped<IProfileRepository, ProfileRepository>();
builder.Services.AddScoped<ICareerRepository, CareerRepository>();
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<IProjectImageRepository, ProjectImageRepository>();
builder.Services.AddScoped<IStatRepository, StatRepository>();
builder.Services.AddScoped<ISocialRepository, SocialRepository>();
builder.Services.AddScoped<IPlaylistRepository, PlaylistRepository>();
builder.Services.AddScoped<IContactMessageRepository, ContactMessageRepository>();

// 5. Business Katmaný Kaydý
builder.Services.AddScoped<IAdminService, AdminManager>();
builder.Services.AddScoped<IProfileService, ProfileManager>();
builder.Services.AddScoped<ICareerService, CareerManager>();
builder.Services.AddScoped<IProjectService, ProjectManager>();
builder.Services.AddScoped<IProjectImageService, ProjectImageManager>();
builder.Services.AddScoped<IStatService, StatManager>();
builder.Services.AddScoped<ISocialService, SocialManager>();
builder.Services.AddScoped<IPlaylistService, PlaylistManager>();
builder.Services.AddScoped<IContactMessageService, ContactMessageManager>();



// 6. OpenAPI/Swagger
builder.Services.AddOpenApiDocument(options =>
{
	options.PostProcess = document =>
	{
		document.Info.Title = "Portfoilo API";
		document.Info.Version = "v1";
		document.Info.Description = "Portfolyo Projesi API Dokümantasyonu";
	};
});

var app = builder.Build();

// Middleware Pipeline
app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
	app.UseOpenApi();
	app.UseSwaggerUi();
}

// JWT Authentication Middleware (Extension Method)
app.UseJwtAuthentication();

app.MapControllers();

app.Run();
