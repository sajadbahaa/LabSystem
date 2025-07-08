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
            // بقية الـ Mappings
        }
    }
}
