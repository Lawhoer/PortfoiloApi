using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Portfoilo.Business.Abstract;
using Portfoilo.Entities.Settings;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Portfoilo.Business.Concrete
{
	/// <summary>
	/// JWT token oluþturma ve doðrulama iþlemlerini yapan servis
	/// </summary>
	public class JwtManager : IJwtService
	{
		private readonly JwtSettings _jwtSettings;

		public JwtManager(IOptions<JwtSettings> jwtSettings)
		{
			_jwtSettings = jwtSettings.Value;
		}

		/// <summary>
		/// Admin için JWT token oluþturur
		/// </summary>
		public string GenerateToken(int adminId, string username)
		{
			// Token içine yerleþtirilecek claim'ler (iddialar)
			var claims = new List<Claim>
			{
				new Claim(ClaimTypes.NameIdentifier, adminId.ToString()),
				new Claim(ClaimTypes.Name, username),
				new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
				new Claim(ClaimTypes.Role, "Admin")
			};

			// Þifreleme için kullanýlacak anahtar
			var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
			var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

			// Token oluþturma
			var token = new JwtSecurityToken(
				issuer: _jwtSettings.Issuer,
				audience: _jwtSettings.Audience,
				claims: claims,
				expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationInMinutes),
				signingCredentials: credentials
			);

			// Token'ý string olarak döndür
			return new JwtSecurityTokenHandler().WriteToken(token);
		}
	}
}
