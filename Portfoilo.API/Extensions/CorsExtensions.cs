namespace Portfoilo.API.Extensions
{
	/// <summary>
	/// CORS yapýlandýrmasý için extension metodlarý
	/// </summary>
	public static class CorsExtensions
	{
		public const string PolicyName = "AllowSpecificOrigins";

		/// <summary>
		/// CORS servislerini DI container'a ekler
		/// </summary>
		public static IServiceCollection AddCorsPolicy(this IServiceCollection services, IConfiguration configuration)
		{
			var allowedOrigins = configuration.GetSection("CorsSettings:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();

			services.AddCors(options =>
			{
				options.AddPolicy(PolicyName, policy =>
				{
					policy.WithOrigins(allowedOrigins)
						  .AllowAnyHeader()
						  .AllowAnyMethod()
						  .AllowCredentials();
				});
			});

			return services;
		}

		/// <summary>
		/// CORS middleware'ini uygulama pipeline'ýna ekler
		/// </summary>
		public static IApplicationBuilder UseCorsPolicy(this IApplicationBuilder app)
		{
			return app.UseCors(PolicyName);
		}
	}
}
