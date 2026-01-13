using Portfoilo.Entities.Exceptions;
using System.Net;
using System.Text.Json;

namespace Portfoilo.API.Middlewares
{
	public class ExceptionMiddleware
	{
		private readonly RequestDelegate _next;

		public ExceptionMiddleware(RequestDelegate next) => _next = next;

		public async Task InvokeAsync(HttpContext context)
		{
			try
			{
				await _next(context); // Her şey yolundaysa devam et
			}
			catch (Exception ex)
			{
				await HandleExceptionAsync(context, ex); // Hata varsa yakala
			}
		}

		private static Task HandleExceptionAsync(HttpContext context, Exception ex)
		{
			context.Response.ContentType = "application/json";

			// Eğer hata bizim fırlattığımız 'BusinessException' ise 400 (Bad Request) dön
			// Değilse (beklenmedik bir hataysa) 500 (Internal Server Error) dön
			context.Response.StatusCode = ex switch
			{
				BusinessException => (int)HttpStatusCode.BadRequest,      // 400
				NotFoundException => (int)HttpStatusCode.NotFound,      // 404
				_ => (int)HttpStatusCode.InternalServerError              // 500 (Geri kalan her şey)
			};
			var response = new
			{
				Status = context.Response.StatusCode,
				Message = ex.Message,
				Type = ex.GetType().Name
			};

			return context.Response.WriteAsync(JsonSerializer.Serialize(response));
		}
	}
}
