using Microsoft.EntityFrameworkCore;

namespace AvikLibrary.Core.Middleware
{
    public class ApiExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ApiExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (ApiException ex)
            {
                await WriteErrorAsync(context, ex.StatusCode, ex.Message, context.TraceIdentifier);
            }
            catch (ConfigurationException)
            {
                await WriteErrorAsync(context, 500, "Ошибка конфигурации сервера", context.TraceIdentifier);
            }
            catch (DbUpdateException ex)
            {
                await WriteErrorAsync(context, 500, ex.Message, context.TraceIdentifier);
            }
            catch (Exception ex)
            {
                await WriteErrorAsync(context, 500, $"Внутренняя ошибка сервера: {ex.Message}", context.TraceIdentifier);
            }
        }

        private static async Task WriteErrorAsync(HttpContext context, int statusCode, string message, string traceId)
        {
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json; charset=utf-8";

            var errorResponse = new ErrorResponse
            {
                Success = false,
                Error = new ErrorDetail
                {
                    StatusCode = statusCode,
                    Message = message,
                    Timestamp = DateTime.UtcNow.ToString("o"),
                    TraceId = traceId
                }
            };

            await context.Response.WriteAsJsonAsync(errorResponse);
        }
    }
}
