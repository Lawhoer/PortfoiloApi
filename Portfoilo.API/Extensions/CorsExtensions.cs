namespace Portfoilo.API.Extensions
{
	/// <summary>
	/// Geliþtirme süreci için tüm CORS isteklerine izin veren extension metodlarý
	/// </summary>
	public static class CorsExtensions
	{
		public const string PolicyName = "AllowAll";

		/// <summary>
		/// Tüm kaynaklara izin veren CORS servisini DI container'a ekler
		/// </summary>
		public static IServiceCollection AddCorsPolicy(this IServiceCollection services, IConfiguration configuration)
		{
			services.AddCors(options =>
			{
				options.AddPolicy(PolicyName, policy =>
				{
					policy.AllowAnyOrigin()   // Herhangi bir domainden gelen isteðe izin ver
						  .AllowAnyHeader()   // Herhangi bir header'a izin ver
						  .AllowAnyMethod();  // Herhangi bir HTTP metoduna (GET, POST vb.) izin ver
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