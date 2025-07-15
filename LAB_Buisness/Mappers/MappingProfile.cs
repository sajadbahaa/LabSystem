using AutoMapper;
using LAB_Buisness.DTOs;
using LAB_DataAccess.Entities;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using System.Reflection;

namespace LAB_Buisness.Mappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Peoples, FindPeopleDto>().ReverseMap();
            CreateMap<Peoples, AddPeopleDto>().ReverseMap();
            CreateMap<Peoples, UpdatePeopleDto>().ReverseMap();

            CreateMap<Patients, FindPatientDto>().
    ForMember(dest => dest.PersonDto, opt => opt.MapFrom(src => src.Persons))
    .ForMember(dest => dest.BloodName, opt => opt.MapFrom(src => src.BloodTypes.BloodTypeName));




            CreateMap<AddPatientDto, Patients>()
     .ForMember(dest => dest.Persons, opt => opt.MapFrom(src => src.AddPersonDto))
     .ForMember(dest => dest.PersonID, opt => opt.Ignore()); // ✅ تجاهله لأنه يُملأ يدويًا

            CreateMap<UpdatePatientDto, Patients>()
                .ForMember(dest => dest.Persons, opt => opt.MapFrom(src => src.UpdatePeopleDto))
                .ForMember(dest => dest.PersonID, opt => opt.Ignore());




            CreateMap<Doctors, FindDoctorsDto>().
                ForMember(dest => dest.personInfo, opt => opt.MapFrom(src => src.Persons))
                .ForMember(dest => dest.SpeciliazeName, opt => opt.MapFrom(src => src.Specialties.Name));



            CreateMap<AddDoctorDto, Doctors>().
                ForMember(dest => dest.Persons, opt => opt.MapFrom(src => src.AddPersonDto))
                .ForMember(dest => dest.PersonID, opt => opt.Ignore());


            CreateMap<UpdateDoctorDto, Doctors>().
                ForMember(dest => dest.Persons, opt => opt.MapFrom(src => src.UpdatePeopleDto))
                .ForMember(dest => dest.PersonID, opt => opt.Ignore())
                .ForMember(dest => dest.SenderID, opt =>
        opt.Condition(src => src.SenderID != default(int))) // شرط التحديث
    
   .ForMember(dest => dest.SpecialzeID, opt =>
        opt.MapFrom((src, dest) => src.SpecialzeID != dest.SpecialzeID ? src.SpecialzeID : dest.SpecialzeID));




            // .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Persons != null ? src.Persons.Name : string.Empty))
            // .ForMember(dest => dest.Age, opt => opt.MapFrom(src => src.Persons != null ? src.Persons.Age : default(byte)))
            //.ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Persons != null ? src.Persons.Address : string.Empty))
            //.ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Persons != null ? src.Persons.Gender : default(byte)))
            //.ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.Persons != null ? src.Persons.Phone : string.Empty));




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