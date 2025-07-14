using AutoMapper;
using LAB_Buisness.DTOs;
using LAB_DataAccess.Entities;

namespace LAB_Buisness.Mappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Peoples, PeopleDto>().ReverseMap();
           
            CreateMap<PatientDto, Peoples>().ReverseMap();
            CreateMap<PatientDto, Patients>().ReverseMap()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Persons != null ? src.Persons.Name : string.Empty))
                .ForMember(dest => dest.Age, opt => opt.MapFrom(src => src.Persons != null ? src.Persons.Age : default(byte)))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Persons != null ? src.Persons.Address : string.Empty))
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Persons != null ? src.Persons.Gender : default(byte)))
                .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.Persons != null ? src.Persons.Phone : string.Empty));

            CreateMap<DoctorsDto, Peoples>().ReverseMap();
            CreateMap<DoctorsDto, Doctors>().ReverseMap()
                 .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Persons != null ? src.Persons.Name : string.Empty))
                 .ForMember(dest => dest.Age, opt => opt.MapFrom(src => src.Persons != null ? src.Persons.Age : default(byte)))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Persons != null ? src.Persons.Address : string.Empty))
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Persons != null ? src.Persons.Gender : default(byte)))
                .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.Persons != null ? src.Persons.Phone : string.Empty));

            CreateMap<Analyces, AnalycesDto>().ReverseMap();
            CreateMap<Results, ResultsDtos>().ReverseMap();
            CreateMap<Categories, CategoriesDtos>().ReverseMap();
            CreateMap<Speciliazees, SpeciliazeesDtos>().ReverseMap();
            CreateMap<Senders, SenderDto>().ReverseMap();
            CreateMap<DaliyNoteDto, DaliyNotes>().ReverseMap();
            CreateMap<AppointmentDto, Appointments>().ReverseMap();
            CreateMap<DevicesDto, Devices>().ReverseMap();
                
        }
    }
}