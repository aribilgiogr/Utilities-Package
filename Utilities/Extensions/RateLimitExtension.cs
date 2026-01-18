using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.RateLimiting;
using System.Threading.Tasks;

namespace Utilities.Extensions
{
    public static class RateLimitExtension
    {
        // A01:2025 - Broken Access Control
        public static IServiceCollection AddSecureRateLimiting(this IServiceCollection services)
        {
            return services.AddRateLimiter(o =>
            {
                o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                // IP bazlı sınırlama: Her IP adresi için 100 istek/dakika
                o.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
                {
                    // Proxy (vekil/ara sunucu) arkasında ise "X-Forward-For" başlığını (header) kullanabiliriz.
                    string key = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                    return RateLimitPartition.GetFixedWindowLimiter(key, factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 100,
                        Window = TimeSpan.FromMinutes(1),
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        QueueLimit = 2
                    });
                });
            });
        }
    }
}
