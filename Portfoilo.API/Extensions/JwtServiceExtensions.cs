using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Portfoilo.Business.Abstract;
using Portfoilo.Business.Concrete;
using Portfoilo.Entities.Settings;
using System.Text;

namespace Portfoilo.API.Extensions
{
	/// <summary>
	/// JWT Authentication servis kayýtlarý için extension metodlarý
	/// </summary>
	public static class JwtServiceExtensions
	{
		/// <summary>
		/// JWT Authentication servislerini DI container'a ekler
		/// </summary>
		public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
		{
			// JWT Settings'i yapýlandýr
			services.Configure<JwtSettings>(configuration.GetSection("JwtSettings"));

			var jwtSettings = configuration.GetSection("JwtSettings").Get<JwtSettings>()!;

			// HMAC-SHA256 en az 32 byte anahtar ister. Anahtar repoda tutulmaz.
			if (Encoding.UTF8.GetByteCount(jwtSettings.Key ?? string.Empty) < 32)
				throw new InvalidOperationException(
					"JwtSettings:Key is missing or shorter than 32 bytes. Set it with 'dotnet user-secrets' or the JwtSettings__Key environment variable.");

			// Authentication yapýlandýrmasý
			services.AddAuthentication(options =>
			{
				options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
				options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
			})
			.AddJwtBearer(options =>
			{
				options.TokenValidationParameters = new TokenValidationParameters
				{
					ValidateIssuer = true,
					ValidateAudience = true,
					ValidateLifetime = true,
					ValidateIssuerSigningKey = true,
					ValidIssuer = jwtSettings.Issuer,
					ValidAudience = jwtSettings.Audience,
					IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key)),
					ClockSkew = TimeSpan.Zero
				};
			});

			services.AddAuthorization();

			return services;
		}

		/// <summary>
		/// JWT Authentication middleware'ini uygulama pipeline'ýna ekler
		/// </summary>
		public static IApplicationBuilder UseJwtAuthentication(this IApplicationBuilder app)
		{
			app.UseAuthentication();
			app.UseAuthorization();

			return app;
		}
	}
}
