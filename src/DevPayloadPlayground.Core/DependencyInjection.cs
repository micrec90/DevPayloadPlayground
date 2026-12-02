using DevPayloadPlayground.Core.Services;
using Microsoft.Extensions.DependencyInjection;

namespace DevPayloadPlayground.Core
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddPayloadPlaygroundCore(this IServiceCollection services)
        {
            services.AddSingleton<JwtDecoderService>();
            services.AddScoped<JsonToolService>();
            services.AddScoped<SchemaValidationService>();
            services.AddScoped<RegexToolService>();
            return services;
        }
    }
}
