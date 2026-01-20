// Uygulamanýn temelini atar. Ayarlar (appsettings.json), loglama ve çevre deðiþkenlerini yükler.
using Microsoft.EntityFrameworkCore;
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

// AutoMapper Kaydý
builder.Services.AddAutoMapper(typeof(MappingProfile));

// 2. DataAccess Katmaný Kaydý
// Birisi IAdminRepository istediðinde ona AdminRepository nesnesi ver.
builder.Services.AddScoped<IAdminRepository, AdminRepository>();
builder.Services.AddScoped<IProfileRepository, ProfileRepository>();
builder.Services.AddScoped<ICareerRepository, CareerRepository>();
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<IProjectImageRepository, ProjectImageRepository>();
builder.Services.AddScoped<IStatRepository, StatRepository>();
builder.Services.AddScoped<ISocialRepository, SocialRepository>();
builder.Services.AddScoped<IPlaylistRepository, PlaylistRepository>();
builder.Services.AddScoped<IContactMessageRepository, ContactMessageRepository>();

// 3. Business Katmaný Kaydý
// Birisi IAdminService istediðinde ona AdminManager nesnesi ver.
builder.Services.AddScoped<IAdminService, AdminManager>();
builder.Services.AddScoped<IProfileService, ProfileManager>();
builder.Services.AddScoped<ICareerService, CareerManager>();
builder.Services.AddScoped<IProjectService, ProjectManager>();
builder.Services.AddScoped<IProjectImageService, ProjectImageManager>();
builder.Services.AddScoped<IStatService, StatManager>();
builder.Services.AddScoped<ISocialService, SocialManager>();
builder.Services.AddScoped<IPlaylistService, PlaylistManager>();
builder.Services.AddScoped<IContactMessageService, ContactMessageManager>();


builder.Services.AddOpenApiDocument(options =>
{
	options.PostProcess = document =>
	{
		document.Info.Title = "Portfoilo API";
		document.Info.Version = "v1";
		document.Info.Description = "Portfolyo Projesi API Dokümantasyonu";
	};
});


/*
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
*/

// Bu satýrdan sonra artýk uygulamanýn yapýsýný inþa eder. Bundan sonra isteklerin (Request) hangi duraklardan geçebileceðini belirleriz.
var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
	// Bu satýrlar Swagger arayüzünün görünmesini saðlar
	app.UseOpenApi();    // OpenAPI dökümanýný (json) oluþturur
	app.UseSwaggerUi();  // Swagger arayüzünü (UI) oluþturur
}


// app.UseAuthorization();

app.MapControllers();

app.Run();
