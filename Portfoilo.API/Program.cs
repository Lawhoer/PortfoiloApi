// Uygulaman�n temelini atar. Ayarlar (appsettings.json), loglama ve �evre de�i�kenlerini y�kler.
using Portfoilo.API.Extensions;
using Serilog;

// Bootstrap Logger - Uygulama ba�lamadan �nce hatalar� yakalamak i�in
SerilogExtensions.CreateBootstrapLogger();

try
{
	Log.Information("Portfoilo API ba�lat�l�yor...");

	var builder = WebApplication.CreateBuilder(args);

	// ===== SERV�S KAYITLARI =====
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
			document.Info.Description = "Portfolyo Projesi API Dok�mantasyonu";
		};
	});

	var app = builder.Build();

	// ===== M�DDLEWARE P�PEL�NE =====
	app.UseSerilogLogging();
	app.UseExceptionHandling();
	app.UseCorsPolicy();

	if (app.Environment.IsDevelopment())
	{
		app.UseOpenApi();
		app.UseSwaggerUi();
	}

	app.UseStaticFiles();
	//app.UseJwtAuthentication();
	app.MapControllers();

	Log.Information("Portfoilo API ba�ar�yla ba�lat�ld�");
	app.Run();
}
catch (Exception ex)
{
	Log.Fatal(ex, "Portfoilo API ba�lat�l�rken kritik hata olu�tu");
}
finally
{
	Log.CloseAndFlush();
}
