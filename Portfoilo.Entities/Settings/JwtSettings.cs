namespace Portfoilo.Entities.Settings
{
	/// <summary>
	/// JWT token ayarlarýný tutan model sýnýfý
	/// </summary>
	public class JwtSettings
	{
		/// <summary>
		/// Token imzalamak için kullanýlan gizli anahtar (min 32 karakter)
		/// </summary>
		public string Key { get; set; } = string.Empty;

		/// <summary>
		/// Token'ý oluþturan taraf (API)
		/// </summary>
		public string Issuer { get; set; } = string.Empty;

		/// <summary>
		/// Token'ý kullanacak taraf (Frontend)
		/// </summary>
		public string Audience { get; set; } = string.Empty;

		/// <summary>
		/// Token geçerlilik süresi (dakika)
		/// </summary>
		public int ExpirationInMinutes { get; set; } = 60;
	}
}
