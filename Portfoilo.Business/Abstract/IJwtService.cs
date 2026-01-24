namespace Portfoilo.Business.Abstract
{
	/// <summary>
	/// JWT token iþlemlerini tanýmlayan interface
	/// </summary>
	public interface IJwtService
	{
		/// <summary>
		/// Admin için JWT token oluþturur
		/// </summary>
		/// <param name="adminId">Admin ID</param>
		/// <param name="username">Admin kullanýcý adý</param>
		/// <returns>JWT token string</returns>
		string GenerateToken(int adminId, string username);
	}
}
