using Serilog;

namespace Portfoilo.API.Extensions
{
	/// <summary>
	/// Serilog loglama servisi için extension metodlarý
	/// </summary>
	public static class SerilogExtensions
	{
		/// <summary>
		/// Serilog Bootstrap Logger'ý oluþturur - Uygulama baþlamadan önce hatalarý yakalamak için
		/// </summary>
		public static void CreateBootstrapLogger()
		{
			Log.Logger = new LoggerConfiguration()
				.WriteTo.Console()
				.CreateBootstrapLogger();
		}

		/// <summary>
		/// Serilog'u host builder'a ekler ve appsettings.json'dan yapýlandýrýr
		/// </summary>
		public static IHostBuilder AddSerilog(this IHostBuilder hostBuilder)
		{
			return hostBuilder.UseSerilog((context, services, configuration) => configuration
				.ReadFrom.Configuration(context.Configuration)
				.ReadFrom.Services(services)
				.Enrich.FromLogContext()
				.Enrich.WithProperty("Application", "Portfoilo.API")
				.Enrich.WithProperty("Environment", context.HostingEnvironment.EnvironmentName));
		}

		/// <summary>
		/// Serilog HTTP Request Logging middleware'ini ekler
		/// </summary>
		public static IApplicationBuilder UseSerilogLogging(this IApplicationBuilder app)
		{
			return app.UseSerilogRequestLogging(options =>
			{
				options.MessageTemplate = "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms";
				options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
				{
					diagnosticContext.Set("RequestHost", httpContext.Request.Host.Value);
					diagnosticContext.Set("UserAgent", httpContext.Request.Headers["User-Agent"].FirstOrDefault());
					diagnosticContext.Set("ClientIP", httpContext.Connection.RemoteIpAddress?.ToString());
				};
			});
		}
	}
}
