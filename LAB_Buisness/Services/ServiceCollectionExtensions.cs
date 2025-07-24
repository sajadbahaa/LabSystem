using FluentValidation;
using LAB_Buisness.Interfaces;
using LAB_Buisness.Repository;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace LAB_Buisness.Services
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // تسجيل خدمات الطبقات المختلفة

            services.AddScoped<IAuthRepository, AuthService>();

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<PatientService>();
            services.AddScoped<DoctorsService>();
            services.AddScoped<AnalycesService>();
            services.AddScoped<ResultsService>();
            services.AddScoped<PeopleService>();
            services.AddScoped<SenderService>();
            services.AddScoped<CategoriesService>();
            services.AddScoped<CategoriesService>();
            services.AddScoped<DaliyNoteService>();
            //services.AddScoped<AppointmentService>();
            services.AddScoped<SpecilzesService>();
            services.AddScoped<DevicesService>();
            services.AddScoped<AnalyzeDeviceRelationService>();
            services.AddScoped<OrderAnalycesService>();
            services.AddScoped<AnalycesPatientsService>();
            
            services.AddScoped<ActivityLogService>();
            // تسجيل AutoMapper - تسجيل كل الـ Profiles في الـ Assemblies المحملة
            services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
           
            // تسجيل جميع الفاليديتورز من الـ Assembly الحالي
            services.AddValidatorsFromAssemblies([Assembly.GetExecutingAssembly()]);

            return services;
        }
    }

}
