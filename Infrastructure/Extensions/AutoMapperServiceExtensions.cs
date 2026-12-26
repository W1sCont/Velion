using Microsoft.Extensions.DependencyInjection;
using Application.Profiles;

namespace Infrastructure.Extensions
{
    public static class AutoMapperServiceExtensions
    {
        public static void AddVelionAutoMapper(this IServiceCollection services)
        {
            services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<VelionProfile>();
            });
        }
    }
}