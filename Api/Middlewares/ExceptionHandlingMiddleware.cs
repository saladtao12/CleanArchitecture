using System.Net;
using System.Text.Json;

namespace Api.Middlewares
{
	public class ExceptionHandlingMiddleware
	{
		private readonly RequestDelegate _next;
		private readonly ILogger<ExceptionHandlingMiddleware> _logger;

		public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
		{
			_next = next;
			_logger = logger;
		}

		public async Task InvokeAsync(HttpContext context)
		{
			try
			{
				await _next(context);
			}
			catch (Exception ex)
			{
				await HandleExceptionAsync(context, ex);
			}
		}

		private async Task HandleExceptionAsync(HttpContext context, Exception exception)
		{
			_logger.LogError(exception, "An error occurred: {Message}", exception.Message);

			context.Response.ContentType = "application/json";

			var response = new ErrorResponse
			{
				Success = false,
				Message = exception.Message
			};

			switch (exception)
			{
				case ArgumentException:
				case ArgumentNullException:
					context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
					response.Message = exception.Message;
					break;

				case KeyNotFoundException:
					context.Response.StatusCode = (int)HttpStatusCode.NotFound;
					response.Message = exception.Message;
					break;

				case InvalidOperationException when exception.Message.Contains("already exists"):
					context.Response.StatusCode = (int)HttpStatusCode.Conflict;
					response.Message = exception.Message;
					break;

				case UnauthorizedAccessException:
					context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
					response.Message = "Unauthorized access";
					break;

				default:
					context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
					response.Message = "An internal server error occurred";
					response.Details = exception.Message; // Only in development
					break;
			}

			var options = new JsonSerializerOptions
			{
				PropertyNamingPolicy = JsonNamingPolicy.CamelCase
			};

			var json = JsonSerializer.Serialize(response, options);
			await context.Response.WriteAsync(json);
		}
	}

	public class ErrorResponse
	{
		public bool Success { get; set; }
		public string Message { get; set; } = string.Empty;
		public string? Details { get; set; }
	}
}
