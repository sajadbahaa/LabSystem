using AutoMapper;
using LAB_Buisness.Auth.Model;
using LAB_Buisness.DTOs;
using LAB_DataAccess.Entities;

namespace LAB_Buisness.Mappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            
            CreateMap<Analyces, AnalycesDto>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Categories.CategoryName)).ReverseMap();

            CreateMap<Results, FindResultsDtos>();
            //CreateMap<Categories, CategoriesDtos>().ReverseMap();

            CreateMap<Doctors, DoctorsDto>()
            .ForMember(dest => dest.SenderName, opt => opt.MapFrom(src => src.Senders != null ? src.Senders.SenderName : null)).ReverseMap();

            CreateMap<SenderDto, Senders>().ReverseMap();
            //CreateMap<DaliyNoteDto, DaliyNotes>().ReverseMap();
            //CreateMap<AppointmentDto, Appointments>().ReverseMap();    
            CreateMap<ApplicationUser, TokenRequestModel>().ReverseMap()
                .ForMember(dest => dest.PasswordHash, opt => opt.MapFrom(src => src.Password));
            CreateMap<ApplicationUser, RegisterModel>().ReverseMap();
            CreateMap<People, FindPeopleDto>();
            CreateMap<AddPeopleDto, People>();
            CreateMap<UpdatePeopleDto, People>();


            // Patients 

            CreateMap<Patients, FindPatientDto>();

            CreateMap<AddPatientDto, Patients>();

            CreateMap<UpdatePatientDto, Patients>();

            CreateMap<UpdatePatientPersonDto, Patients>();







        }
    }
}