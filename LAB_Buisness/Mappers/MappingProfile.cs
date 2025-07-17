using AutoMapper;
using LAB_Buisness.DTOs;
using LAB_DataAccess.Entities;

namespace LAB_Buisness.Mappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<PatientDto, Patients>().ReverseMap()
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.User!.Id));

            CreateMap<Analyces, AnalycesDto>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Categories.CategoryName)).ReverseMap();

            CreateMap<Results, ResultsDtos>().ReverseMap();
            CreateMap<Categories, CategoriesDtos>().ReverseMap();

            CreateMap<Doctors, DoctorsDto>()
            .ForMember(dest => dest.SenderName, opt => opt.MapFrom(src => src.Senders != null ? src.Senders.SenderName : null)).ReverseMap();

            CreateMap<SenderDto, Senders>().ReverseMap();
            CreateMap<DaliyNoteDto, DaliyNotes>().ReverseMap();
            CreateMap<AppointmentDto, Appointments>().ReverseMap();    
        }
    }
}