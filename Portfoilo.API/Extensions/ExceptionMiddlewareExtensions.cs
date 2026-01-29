using Portfoilo.API.Middlewares;

namespace Portfoilo.API.Extensions
{
	/// <summary>
	/// Exception handling middleware için extension metodlarý
	/// </summary>
	public static class ExceptionMiddlewareExtensions
	{
		/// <summary>
		/// Global exception handling middleware'ini pipeline'a ekler.
		/// Tüm uygulama hatalarýný yakalar ve uygun HTTP response döner.
		/// </summary>
		public static IApplicationBuilder UseExceptionHandling(this IApplicationBuilder app)
		{
			return app.UseMiddleware<ExceptionMiddleware>();
		}
	}
}
