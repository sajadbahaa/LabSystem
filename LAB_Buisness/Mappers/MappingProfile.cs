using AutoMapper;
using LAB_Buisness.Auth.Model;
using LAB_Buisness.DTOs;
using LAB_Buisness.DTOs.Auth;
using LAB_DataAccess.Entities;
using Microsoft.AspNetCore.Identity;

namespace LAB_Buisness.Mappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<ApplicationUser, UserDto>()
             .ForMember(dest => dest.Roles, opt => opt.Ignore())
             .ForMember(dest => dest.IsLocked,
                 opt => opt.MapFrom(src => src.LockoutEnabled && src.LockoutEnd.HasValue && src.LockoutEnd.Value > DateTimeOffset.UtcNow))
             .ForMember(dest => dest.LastLoginDate, opt => opt.MapFrom(src => src.LastLoginDate));

            CreateMap<Analyces, AnalycesDto>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Categories.CategoryName)).ReverseMap();

            CreateMap<Results, FindResultsDtos>();
            //CreateMap<Categories, CategoriesDtos>().ReverseMap();

            CreateMap<Doctors, DoctorsDto>()
            .ForMember(dest => dest.SenderName, opt => opt.MapFrom(src => src.Senders != null ? src.Senders.SenderName : null)).ReverseMap();

            CreateMap<SenderDto, Senders>().ReverseMap();
            //CreateMap<DaliyNoteDto, DaliyNotes>().ReverseMap();
            //CreateMap<AppointmentDto, Appointments>().ReverseMap();
            //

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

            CreateMap<Patients, FindPatientDto>();

            CreateMap<AddPatientDto, Patients>();

            CreateMap<UpdatePatientDto, Patients>();

            CreateMap<UpdatePatientPersonDto, Patients>();







        }
    }
}