using AutoMapper;
using LAB_Buisness.DTOs;
using LAB_DataAccess.Entities;

namespace LAB_Buisness.Mappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<People, PeopleDto>().ReverseMap();
            CreateMap<PatientDto, Patients>().ReverseMap().ForMember(
                dest => dest.PersonName,
                opt => opt.MapFrom(src => src.Persons != null ? src.Persons.Name : null)
            );
        }
    }
}
