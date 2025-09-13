using Microsoft.AspNetCore.Builder;
using Serilog;
namespace EasyAccounting.CrossCutting.Logging
{
    public static class SerilogExtensions
    {
        public static WebApplicationBuilder UseSerilog(this WebApplicationBuilder builder)
        {
            var cfg = builder.Configuration;
            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(cfg)
                .Enrich.FromLogContext()
                .CreateLogger();

            builder.Host.UseSerilog();
            return builder;
        }
    }
}
