using Microsoft.IdentityModel.Protocols.OpenIdConnect;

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
                await WriteErrorAsync(context, ex.StatusCode, ex.Message);
            }
            catch (ConfigurationException)
            {
                await WriteErrorAsync(context, 500, "Внутренняя ошика сервера");
            }
            catch (Exception)
            {
                await WriteErrorAsync(context, 500, "Внутренняя ошика сервера");
            }
        }

        private static async Task WriteErrorAsync(HttpContext context, int statusCode, string message)
        {
            context.Response.StatusCode = statusCode;
            await context.Response.WriteAsJsonAsync(message);
        }
    }
}
