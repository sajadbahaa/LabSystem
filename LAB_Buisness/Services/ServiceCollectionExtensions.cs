using FluentValidation;
using LAB_Buisness.Interfaces;
using LAB_Buisness.Repository;
using LAB_DataAccess.Entities;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace LAB_Buisness.Services
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // تسجيل خدمات الطبقات المختلفة

            // services.AddScoped<IAuthService, AuthService>();
            // services.AddScoped<ITokenService, TokenService>();

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddScoped<PeopleService>();
            services.AddScoped<PatientService>();
            services.AddScoped<DoctorsService>();
            services.AddScoped<AnalycesService>();
            services.AddScoped<ResultsService>();
            services.AddScoped<SpeciliazeesService>();
            services.AddScoped<CategoriesService>();
            services.AddScoped<DaliyNoteService>();
            services.AddScoped<SenderService>();
            services.AddScoped<AppointmentService>();

            // تسجيل AutoMapper - تسجيل كل الـ Profiles في الـ Assemblies المحملة
            services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
           

            // تسجيل جميع الفاليديتورز من الـ Assembly الحالي
            services.AddValidatorsFromAssemblies([Assembly.GetExecutingAssembly()]);

            return services;
        }
    }

}
