
using LAB_Buisness.Interfaces;
using LAB_Buisness.Mappers;
using LAB_Buisness.Repository;
using Microsoft.Extensions.DependencyInjection;

namespace LAB_Buisness.Services
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {

            // Services

            // services.AddScoped<IAuthService, AuthService>();
            // services.AddScoped<ITokenService, TokenService>();
            services.AddTransient<IUnitOfWork, UnitOfWork>();
            services.AddScoped<PeopleService>();

            // AutoMapper
            services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
            //services.AddAutoMapper(typeof(MappingProfile));

            return services;
        }
    }
}
