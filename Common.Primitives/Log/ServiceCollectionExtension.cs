using Common.Primitives.Log.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Common.Primitives.Log
{
    public static class ServiceCollectionExtension
    {
        public static void RegisterLogger(this IServiceCollection services, IConfiguration configuration)
        {
            var loggerConfig = new LoggerConfiguration();
            configuration.GetSection("Logging").Bind(loggerConfig);

            services.AddSingleton<ILogger, Logger>();
            foreach(var provider in loggerConfig.GetLogProviders())
            {
                services.AddSingleton(provider);
                if (provider is ILoggerModel model)
                {
                    services.AddSingleton(model);
                }
            }
        }
    }
}
