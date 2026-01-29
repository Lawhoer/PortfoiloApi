using Portfoilo.Entities.Exceptions;
using System.Net;
using System.Text.Json;

namespace Portfoilo.API.Middlewares
{
	public class ExceptionMiddleware
	{
		private readonly RequestDelegate _next;
		private readonly ILogger<ExceptionMiddleware> _logger;

		public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
		{
			_next = next;
			_logger = logger;
		}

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

		private Task HandleExceptionAsync(HttpContext context, Exception ex)
		{
			context.Response.ContentType = "application/json";

			// Eğer hata bizim fırlattığımız 'BusinessException' ise 400 (Bad Request) dön
			// Değilse (beklenmedik bir hataysa) 500 (Internal Server Error) dön
			context.Response.StatusCode = ex switch
			{
				BusinessException => (int)HttpStatusCode.BadRequest,      // 400
				NotFoundException => (int)HttpStatusCode.NotFound,        // 404
				_ => (int)HttpStatusCode.InternalServerError              // 500 (Geri kalan her şey)
			};

			// Loglama - Hata tipine göre farklı log seviyeleri
			var requestPath = context.Request.Path;
			var requestMethod = context.Request.Method;

			switch (ex)
			{
				case NotFoundException notFoundEx:
					_logger.LogWarning(
						"Kaynak bulunamadı: {RequestMethod} {RequestPath} - {Message}",
						requestMethod, requestPath, notFoundEx.Message);
					break;

				case BusinessException businessEx:
					_logger.LogWarning(
						"İş kuralı hatası: {RequestMethod} {RequestPath} - {Message}",
						requestMethod, requestPath, businessEx.Message);
					break;

				default:
					_logger.LogError(
						ex,
						"Beklenmeyen hata: {RequestMethod} {RequestPath} - {Message}",
						requestMethod, requestPath, ex.Message);
					break;
			}

			var response = new
			{
				Status = context.Response.StatusCode,
				Message = ex.Message,
				Type = ex.GetType().Name,
				TraceId = context.TraceIdentifier
			};

			return context.Response.WriteAsync(JsonSerializer.Serialize(response));
		}
	}
}
