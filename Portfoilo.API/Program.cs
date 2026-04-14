// Uygulamanýn temelini atar. Ayarlar (appsettings.json), loglama ve çevre deðiþkenlerini yükler.
using Portfoilo.API.Extensions;
using Serilog;

// Bootstrap Logger - Uygulama baþlamadan önce hatalarý yakalamak için
SerilogExtensions.CreateBootstrapLogger();

try
{
	Log.Information("Portfoilo API baþlatýlýyor...");

	var builder = WebApplication.CreateBuilder(args);

	// ===== SERVÝS KAYITLARI =====
	builder.Host.AddSerilog();
	builder.Services.AddControllers();
	builder.Services.AddCorsPolicy(builder.Configuration);
	builder.Services.AddJwtAuthentication(builder.Configuration);
	builder.Services.AddApplicationServices(builder.Configuration);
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

	// ===== MÝDDLEWARE PÝPELÝNE =====
	app.UseSerilogLogging();
	app.UseExceptionHandling();
	app.UseCorsPolicy();

	if (app.Environment.IsDevelopment())
	{
		app.UseOpenApi();
		app.UseSwaggerUi();
	}

	//app.UseJwtAuthentication();
	app.MapControllers();

	Log.Information("Portfoilo API baþarýyla baþlatýldý");
	app.Run();
}
catch (Exception ex)
{
	Log.Fatal(ex, "Portfoilo API baþlatýlýrken kritik hata oluþtu");
}
finally
{
	Log.CloseAndFlush();
}
