using AutoMapper;
using LAB_Buisness.Auth.Model;
using LAB_Buisness.DTOs;
using LAB_Buisness.DTOs.Auth;
using LAB_DataAccess.Entities;

namespace LAB_Buisness.Mappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Devices, DeviesDto>().ReverseMap();

            CreateMap<Analyces, AnalycesQuery>()
            .ForMember(dest => dest.CategoryName,
                       opt => opt.MapFrom(src => src.Categories != null ? src.Categories.CategoryName : null))
            .ForMember(dest => dest.DeviceID,
                       opt => opt.MapFrom(src => src.DeviceAndAnalysisRelations != null
                           ? src.DeviceAndAnalysisRelations.Select(d => d.DeviceID).ToList()
                           : new List<short>()))
            .ForMember(dest => dest.DeviceName,
                       opt => opt.MapFrom(src => src.DeviceAndAnalysisRelations != null
                           ? string.Join(", ", src.DeviceAndAnalysisRelations
                               .Select(d => d.Device != null ? d.Device.DeviceName : string.Empty))
                           : null));

            CreateMap<ActivityLogsDto, ActivityLogs>().ReverseMap();

            CreateMap<Analyces, AnalycesDto>()
             .ForMember(dest => dest.DeviceID, opt
                      => opt.MapFrom(src => src.DeviceAndAnalysisRelations.Select(d => d.DeviceID).ToList()));

            CreateMap<AnalycesDto, Analyces>()
                .ForMember(dest => dest.AnalyssisID, opt => opt.Ignore())
                .ForMember(dest => dest.DeviceAndAnalysisRelations, opt => opt.Ignore());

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

            CreateMap<AppointmentDto, Appointments>().ReverseMap();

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

            CreateMap<Patients, PatientDto>()
           .IncludeMembers(p => p.Person);

            CreateMap<People, PatientDto>().ReverseMap();

            CreateMap<PatientDto, Patients>()
                .ForMember(dest => dest.Person, opt => opt.MapFrom(src => src));


            CreateMap<Doctors, DoctorsDto>()
          .IncludeMembers(p => p.Person);

            CreateMap<People, DoctorsDto>().ReverseMap();

            CreateMap<DoctorsDto, Doctors>()
                .ForMember(dest => dest.Person, opt => opt.MapFrom(src => src));

            CreateMap<Doctors, FindDoctorDto>()
                .ForMember(dest => dest.SpecialzeName, opt => opt.MapFrom(src => src.speciliaze.Name));

            // Daily Notes :
            CreateMap<DailyNotes, DaliyNoteDto>().ReverseMap();

            CreateMap<ResultsDto,Results >().
                ForMember(x=>x.SubOrdesrAnalycesResult,opt=>opt.Ignore())
                .ForMember(x => x.ResultID, opt => opt.Ignore());

            CreateMap<Results, ResultsDto>().ReverseMap();

            CreateMap<Devices, DeviesDto>().ReverseMap()
                .ForMember(x=>x.DeviceID,opt=>opt.Ignore());


             CreateMap<OrderAnalyzeDto, Orders>()
            .ForMember(x => x.Patient, opt => opt.Ignore())
            .ForMember(x => x.Doctor, opt => opt.Ignore())
            .ForMember(x => x.User, opt => opt.Ignore())
            .ForMember(x => x.Appointments, opt => opt.Ignore())
            .ForMember(x => x.SubOrderAnalycesPatients, opt => opt.Ignore())
            ;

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

        }
    }
}