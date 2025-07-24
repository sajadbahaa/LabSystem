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
            CreateMap<Categories, CategoriesDtos>().ReverseMap()
                .ForMember(x => x.CategoryID, opt => opt.Ignore());

            // Senders
            CreateMap<Senders, SendersDto>().ReverseMap()
                .ForMember(x => x.SenderID, opt => opt.Ignore());

            // Specilazese.
            CreateMap<Speciliazees, SpeciliazeesDtos>().ReverseMap()
                .ForMember(x => x.SpeciliazeID, opt => opt.Ignore());

            //CreateMap<AppointmentDto, Appointments>().ReverseMap();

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
            CreateMap<People, FindPeopleDto>();
            CreateMap<AddPeopleDto, People>();
            CreateMap<UpdatePeopleDto, People>();

            // Patients 
            CreateMap<Patients, FindPatientDto>()
                .ForMember(x => x.Name, opt => opt.MapFrom(y => y.Person.Name));

            CreateMap<AddPatientDto, Patients>();

            CreateMap<UpdatePatientDto, Patients>();

            CreateMap<UpdatePatientPersonDto, Patients>();

            // Doctor .
            CreateMap<Doctors, FindDoctorsDto>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Person!.Name))
            .ForMember(x => x.SpecialzeName, opt => opt.MapFrom(src => src.speciliaze!.Name));

            CreateMap<AddDoctorsDto, Doctors>()
                .ForMember(dest => dest.SenderID,
                    opt => opt.MapFrom(src => src.SenderID == 0 ? null : src.SenderID))
                .ForMember(dest => dest.Person, opt => opt.Ignore())
                .AfterMap((dto, entity) =>
                {
                    entity.Person = new People { Name = dto.Name! };
                })
   // نتجاهل التعيين التلقائي
   // بنضبطه يدوي
   .ForMember(dest => dest.speciliaze, opt => opt.Ignore())
            .ForMember(dest => dest.Senders, opt => opt.Ignore())    // تجاهل الملاحة
            .ForMember(dest => dest.ordersAnalacyces, opt => opt.Ignore()); // تجاهل مجموعة 


            CreateMap<UpdateDoctorsDto, Doctors>()
    .ForMember(dest => dest.SenderID, opt => opt.Ignore())
    .ForMember(x => x.ordersAnalacyces, opt => opt.Ignore())// For nested property
    .AfterMap((dto, entity) =>
    {
        if (dto.SenderID != 0 && dto.SenderID != entity.SenderID)
            entity.SenderID = dto.SenderID;

        else
        {
            entity.SenderID = null;
        }
        if (entity.Person != null)
        {
            if (entity.Person.Name != dto.Name)
                entity.Person.Name = dto.Name;
        }


        if (dto.speciliazeID != entity.SpecialzeID)
            entity.SpecialzeID = dto.speciliazeID;
    });
            // Daily Notes :
            CreateMap<DaliyNotes, DaliyNoteDto>().ReverseMap()
                .ForMember(x => x.DaliyNoteID, opt => opt.Ignore())
                .ForMember(x => x.User, opt => opt.Ignore());

            CreateMap<ResultsDto,Results >().
                ForMember(x=>x.subOrdesrAnalycesResult,opt=>opt.Ignore())
                .ForMember(x => x.ResultID, opt => opt.Ignore());

            CreateMap<Results, ResultsDto>().ReverseMap();

            CreateMap<Devices, DeviesDtos>().ReverseMap()
                .ForMember(x=>x.DeviceID,opt=>opt.Ignore());

            // Device && Analyze Relations

            CreateMap<AddAnalyzeDeviceRelationDtos, DeviceAndAnalysisRelations>
                ().ReverseMap()
            ;

            CreateMap<DeviceAndAnalysisRelations, FindAnalyzeDeviceRelationDtos>
                ().
                ForMember(x => x.DeviceName, opt => opt.MapFrom(y => y.Device.DeviceName))
               .ForMember(x => x.AnylysisName, opt => opt.MapFrom(y => y.Analysis.AnylysisName));

            CreateMap<UpdateAnalyzeRelationDtos, Analyces>().
                 ForMember(x => x.Categories, opt => opt.Ignore())
                .ForMember(x => x.User, opt => opt.Ignore())
                 ;


            CreateMap<UpdateDeviceInfoRelationDtos, Devices>()
                .ForMember(x => x.DeviceID, opt => opt.Ignore());

            CreateMap<ReplaceDeviceIDRelationDtos, DeviceAndAnalysisRelations>()

    .ForMember(x => x.Analysis, opt => opt.Ignore()).
     ForMember(x=>x.AnalysisID, opt => opt.Ignore()).
     ForMember(x=>x.Device,opt=>opt.Ignore()).
    AfterMap((dto, entity) =>
    {
        entity.DeviceID = entity.DeviceID != dto.DeviceID ? dto.DeviceID : entity.DeviceID;
    });



            
             CreateMap<OrderAnalyzeDto, OrdersAnalacyces>()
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



            CreateMap< OrdersAnalacyces, FindOrderAnalyzeDto>().ReverseMap()
                .ForMember(x => x.Patient, opt => opt.Ignore())
            .ForMember(x => x.Doctor, opt => opt.Ignore())
            .ForMember(x => x.User, opt => opt.Ignore())
            .ForMember(x => x.Appointments, opt => opt.Ignore())
            .ForMember(x => x.SubOrderAnalycesPatients, opt => opt.Ignore())
            ;









        }
    }
}