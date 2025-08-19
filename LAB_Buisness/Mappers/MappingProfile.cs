using AutoMapper;
using LAB_Buisness.Auth.Model;
using LAB_Buisness.DTOs;
using LAB_Buisness.DTOs.Auth;
using LAB_DataAccess.Entities;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Reflection;
using System.Runtime.Serialization;

namespace LAB_Buisness.Mappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<DeviceAndAnalysisDto, DeviceAndAnalysisRelations>().ReverseMap();

            CreateMap<Analyces, AnalycesQuery>()
            .ForMember(dest => dest.CategoryName,
                       opt => opt.MapFrom(src => src.Categories != null ? src.Categories.CategoryName : null));

            CreateMap<Analyces, AnalycesDto>().ReverseMap();

            CreateMap<ActivityLogsDto, ActivityLogs>().ReverseMap();

            CreateMap<ApplicationUser, UserDto>()
             .ForMember(dest => dest.Roles, opt => opt.Ignore())
             .ForMember(dest => dest.IsLocked,
                 opt => opt.MapFrom(src => src.LockoutEnabled && src.LockoutEnd.HasValue
                 && src.LockoutEnd.Value > DateTimeOffset.UtcNow))
             .ForMember(dest => dest.LastLoginDate, opt => opt.MapFrom(src => src.LastLoginDate));

            // Category
            CreateMap<Categories, CategoriesDtos>().ReverseMap();

            // Senders
            CreateMap<Senders, SendersDto>().ReverseMap();
               

            // Specilazese.
            CreateMap<Speciliazees, SpeciliazeesDtos>().ReverseMap()
                .ForMember(x => x.SpeciliazeID, opt => opt.Ignore());

            // Appointments
            CreateMap<AppointmentDto, Appointments>().ReverseMap();

            CreateMap<Appointments, FindAppointmentsDto>()
                .ForMember(dest => dest.PatientName,
        opt => opt.MapFrom(src => src.Order.Patient!.Person.Name));

            CreateMap<ApplicationUser, AuthModel>()

                     .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
                     .ForMember(dest => dest.Phones, opt => opt.MapFrom(src => src.PhoneNumber))
                     .ForMember(dest => dest.Token, opt => opt.Ignore())
                     .ForMember(dest => dest.Roles, opt => opt.Ignore())
                     .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.Id))
                     .ForMember(dest => dest.IsAuthenticated, opt => opt.MapFrom(src => true))
                     .ForMember(dest => dest.RefreshToken, opt => opt.Ignore())
                     .ForMember(dest => dest.RefreshTokenExpiresOn, opt => opt.Ignore());

            CreateMap<ApplicationUser, TokenRequestModel>().ReverseMap()
                .ForMember(dest => dest.PasswordHash, opt => opt.MapFrom(src => src.Password));

            CreateMap<ApplicationUser, RegisterModel>().ReverseMap();


            CreateMap<PeopleDto, People>().ReverseMap();

            // Entity → DTO
            CreateMap<Patients, PatientDto>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Person.Name))
                .ForMember(dest => dest.Age, opt => opt.MapFrom(src => src.Person.Age))
                .ForMember(dest => dest.gender, opt => opt.MapFrom(src => src.Person.gender))
                .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.Person.Phone));


            CreateMap<People, PatientDto>();
            CreateMap<PatientDto , Senders>();
            CreateMap<Senders, PatientDto>();
            // من DTO → Entity
            CreateMap<PatientDto, Patients>()
                .ForMember(dest => dest.Person, opt => opt.MapFrom(src => src));
            
            CreateMap<PatientDto, People>();


            CreateMap<Doctors, DoctorsDto>()
          .IncludeMembers(p => p.Person);

            CreateMap<People, DoctorsDto>().ReverseMap();

            CreateMap<DoctorsDto, Doctors>()
                .ForMember(dest => dest.Person, opt => opt.MapFrom(src => src));

            CreateMap<Doctors, FindDoctorDto>()
                .ForMember(dest => dest.SpecialzeName, opt => opt.MapFrom(src => src.Speciliaze.Name));

            // Daily Notes :
            CreateMap<DailyNotes, DaliyNoteDto>().ReverseMap();

            CreateMap<ResultsDto,Results >().
                ForMember(x=>x.SubOrdesrAnalycesResult,opt=>opt.Ignore())
                .ForMember(x => x.ResultID, opt => opt.Ignore());

            CreateMap<Results, ResultsDto>().ReverseMap()
                ;


            CreateMap<Devices, DeviesDto>().ReverseMap()
                .ForMember(x=>x.DeviceID,opt=>opt.Ignore());


            CreateMap<OrderAnalyzeDto, Orders>()
           .ForMember(x => x.Patient, opt => opt.Ignore())
           .ForMember(x => x.Doctor, opt => opt.Ignore())
           .ForMember(x => x.User, opt => opt.Ignore())
           .ForMember(x => x.Appointments, opt => opt.Ignore())
           .ForMember(x => x.SubOrderAnalycesPatients, opt => opt.Ignore())
           .ForMember(x => x.Senders, opt => opt.Ignore())
           ;


            CreateMap<OrderAnalyzeDto, Orders>()
           .ForMember(x => x.Patient, opt => opt.Ignore())
           .ForMember(x => x.Doctor, opt => opt.Ignore())
           .ForMember(x => x.User, opt => opt.Ignore())
           .ForMember(x => x.Appointments, opt => opt.Ignore())
           .ForMember(x => x.SubOrderAnalycesPatients, opt => opt.Ignore())
           .ForMember(x => x.Senders, opt => opt.Ignore())
           ;


            CreateMap<FindOrderAnalyzeDto, Senders>()
            .ForMember(x => x.SenderName, opt => opt.MapFrom(x => x.SenderName))
            .ForMember(x => x.SenderID, opt => opt.Ignore());
            


            CreateMap<SubOrderAnalayzePatientDtos , SubOrderAnalycesPatients>()
                .ForMember(x => x.Order, opt => opt.Ignore())
                .ForMember(x => x.AnalycesPatients, opt => opt.Ignore())
                .ForMember(x => x.PatientAnaliseID, opt => opt.Ignore())
                .ForMember(x => x.SubOrderAnalycePatientID, opt => opt.Ignore());


            CreateMap<AnalzePatientDtos, AnalycesPatients>()
                .ForMember(x => x.AnylisePatientID, opt => opt.Ignore())
                .ForMember(x => x.SubOrderAnalycesPatient, opt => opt.Ignore())
                .ForMember(x => x.Analyces, opt => opt.Ignore());

            CreateMap<AnalycesPatients, AnalzePatientDtos>();

            CreateMap<ReplaceAnalzePatientDtos, AnalycesPatients>()
                .ForMember(x => x.AnylisePatientID, opt => opt.Ignore())
                .ForMember(x => x.SubOrderAnalycesPatient, opt => opt.Ignore())
                .ForMember(x => x.Analyces, opt => opt.Ignore());

            CreateMap< Orders, FindOrderAnalyzeDto>().ReverseMap()
                .ForMember(x => x.Patient, opt => opt.Ignore())
            .ForMember(x => x.Doctor, opt => opt.Ignore())
            .ForMember(x => x.User, opt => opt.Ignore())
            .ForMember(x => x.Appointments, opt => opt.Ignore())
            .ForMember(x => x.SubOrderAnalycesPatients, opt => opt.Ignore());

            CreateMap<Orders, FindOrderAnalyzeDto>()
                .ForMember(x => x.SenderName, opt => opt.MapFrom(x => x.Senders != null ? x.Senders.SenderName : null))
            .ForMember(x => x.SenderID, opt => opt.MapFrom(x => x.SenderID))
            .ForMember(x => x.OrderID, opt => opt.MapFrom(x => x.OrderID))
            .ForMember(x => x.OrderStatus, opt => opt.MapFrom(x => x.OrderStatus))
            .ForMember(x => x.note, opt => opt.MapFrom(x => x.note))
            .ForMember(x => x.PatientID, opt => opt.MapFrom(x => x.PatientID))
            .ForMember(x => x.DoctorID, opt => opt.MapFrom(x => x.DoctorID))
            .ForMember(x => x.UserID, opt => opt.MapFrom(x => x.UserID)).
            ForMember(x => x.CreateAt, opt => opt.MapFrom(x => x.CreateAt));

        }
    }
}