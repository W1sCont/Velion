using Microsoft.Extensions.DependencyInjection;
using Application.Interfaces;
using Infrastructure.Services;
using Infrastructure.Repositories;
using Application.Repositories;

namespace Infrastructure.Extensions
{
    public static class VelionServicesExtensions
    {
        public static void AddVelionServices(this IServiceCollection services)
        {
            services.AddScoped<IMediaContentService, MediaService>();
            services.AddScoped(typeof(IRepository<>), typeof(EFRepository<>));
            services.AddScoped<IMediaContentRepository, MediaContentRepository>();
            services.AddScoped<IUserService, UserService>();
        }
    }
}
