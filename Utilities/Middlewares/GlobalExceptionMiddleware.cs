using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;
using Utilities.Responses;

namespace Utilities.Middlewares
{
    public class GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger, IHostEnvironment env)
    {
        private static readonly JsonSerializerOptions jsonOpt = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // Bir sorun çıkmaması durumunda kullanıcıdan gelen istek bir sonraki middleware adımına aktarılır.
                await next(context);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Beklenmeyen bir hata oluştu!: {Message}", ex.Message);
                await handleExceptionAsync(context, ex);
            }
        }

        private async Task handleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            // TraceId takibi:
            var traceId = context.TraceIdentifier;
            var isDev = env.IsDevelopment();
            var response = new ExceptionResponse(
                Message: isDev ? exception.Message : "Sunucu tarafında beklenmeyen hata!",
                TraceId: traceId,
                Detail: isDev ? exception.StackTrace : null
                );

            await context.Response.WriteAsJsonAsync(JsonSerializer.Serialize(response, jsonOpt));
        }
    }
}
