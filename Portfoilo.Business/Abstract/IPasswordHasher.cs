namespace Portfoilo.Business.Abstract
{
	/// <summary>
	/// Þifre hashing ve doðrulama iþlemleri için servis interface'i
	/// </summary>
	public interface IPasswordHasher
	{
		/// <summary>
		/// Düz metni hashler (BCrypt kullanarak)
		/// </summary>
		/// <param name="password">Hashlenecek þifre</param>
		/// <returns>Hashlenmiþ þifre</returns>
		string HashPassword(string password);

		/// <summary>
		/// Þifrenin hash ile eþleþip eþleþmediðini doðrular
		/// </summary>
		/// <param name="password">Kullanýcýnýn girdiði düz þifre</param>
		/// <param name="hashedPassword">Veritabanýndaki hashlenmiþ þifre</param>
		/// <returns>Eþleþme durumu</returns>
		bool VerifyPassword(string password, string hashedPassword);
	}
}
