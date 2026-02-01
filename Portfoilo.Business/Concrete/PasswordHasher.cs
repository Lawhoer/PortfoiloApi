using Portfoilo.Business.Abstract;

namespace Portfoilo.Business.Concrete
{
	/// <summary>
	/// BCrypt kullanarak þifre hashing ve doðrulama iþlemlerini yapan servis
	/// </summary>
	public class PasswordHasher : IPasswordHasher
	{
		/// <summary>
		/// Düz metni hashler (BCrypt kullanarak)
		/// WorkFactor: 12 (Güvenlik ve performans dengesi)
		/// </summary>
		public string HashPassword(string password)
		{
			if (string.IsNullOrWhiteSpace(password))
				throw new ArgumentException("Þifre boþ olamaz.", nameof(password));

			return BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12);
		}

		/// <summary>
		/// Þifrenin hash ile eþleþip eþleþmediðini doðrular
		/// </summary>
		public bool VerifyPassword(string password, string hashedPassword)
		{
			if (string.IsNullOrWhiteSpace(password))
				return false;

			if (string.IsNullOrWhiteSpace(hashedPassword))
				return false;

			try
			{
				return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
			}
			catch
			{
				// Hash formatý bozuksa false döner
				return false;
			}
		}
	}
}
