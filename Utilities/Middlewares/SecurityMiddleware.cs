using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Utilities.Middlewares
{
    // https://owasp.org/www-project-top-ten/
    public class SecurityMiddleware(RequestDelegate next, ILogger<SecurityMiddleware> logger, IHostEnvironment env)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            var headers = context.Response.Headers;

            // A05:2025 - Injection & XSS 
            if (!headers.ContainsKey("Content-Security-Policy"))
                headers.Append("Content-Security-Policy", "default-src 'self'; img-src 'self'; data: https:; script-src 'self'; style-src 'self' 'unsafe-inline'; object-src 'none'; base-uri 'self'; form-action 'self; frame-ancestors 'none'");

            if (!headers.ContainsKey("X-XSS-Protection"))
                headers.Append("X-XSS-Protection","1; mode=block");

            // A02:2025 - Security Misconfiguration
            // MIME Sniffing
            if (!headers.ContainsKey("X-Content-Type-Options"))
                headers.Append("X-Content-Type-Options", "nosniff");

            // Clickjacking
            if (!headers.ContainsKey("X-Frame-Options"))
                headers.Append("X-Frame-Options", "DENY");

            // A04:2025 - Cryptographic Failures
            // Sadece HTTPS zorla, HSTS
            if (!context.Request.IsHttps)
                headers.Append("Strict-Transport-Security", "max-age=31536000; includeSubDomains"); // app.UseHSTS()

            // A03:2025 - Software Supply Chain Failures
            headers.Remove("X-Powered-By");
            headers.Remove("Server");
            headers.Remove("X-AspNet-Version");
            headers.Remove("X-AspNetMvc-Version");

            // Modern Tarayıcı Kısıtlamaları
            if (!headers.ContainsKey("Permissions-Policy"))
                headers.Append("Permissions-Policy","camera=(), geolocation=(), gyroscope=(), magnemeter=(), microphone=(), payment=(), usb=(), accelerometer=()");

            // Referrer bilgisinin gönderilmesini engeller. Gizlilik için önemlidir.
            headers.Append("Referrer-Policy", "no-referrer");
            
            await next(context);
        }
    }
}
