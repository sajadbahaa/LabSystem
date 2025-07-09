using AutoMapper;
using LAB_Buisness.DTOs.People;
using LAB_DataAccess.Entities;

namespace LAB_Buisness.Mappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<People, PeopleFindDto>().ReverseMap();
            // بقية الـ Mappings
        }
    }
}
