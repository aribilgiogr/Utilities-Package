using Microsoft.AspNetCore.Builder;
using Serilog;

namespace Utilities.Extensions
{
    public static class LoggerExtensions
    {
        public static void ConfigureSerilog(this WebApplicationBuilder builder)
        {
            // Serilog yapılandırması: appsetting.json'dan okur.
            Log.Logger = new LoggerConfiguration().ReadFrom.Configuration(builder.Configuration)
                .Enrich.FromLogContext()
                .Enrich.WithProperty("MachineName", Environment.MachineName)
                .WriteTo.Console()
                .WriteTo.Async(a => a.File("logs/log-.txt", rollingInterval: RollingInterval.Day))
                .CreateLogger();

            builder.Host.UseSerilog();
        }
    }
}
