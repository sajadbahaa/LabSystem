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

           





            // Anaylacyes . 

            CreateMap<Analyces, FindAnalycesDto>().
                ForMember(dest=>dest.CategoryName,opt=>opt.MapFrom(src=>src.Categories.CategoryName));
            CreateMap<AddAnalycesDto, Analyces>()
            .ForMember(dest => dest.Categories, opt => opt.Ignore());;


            CreateMap<UpdateAnalycesDto, Analyces>();




// Results

            CreateMap<Results, FindResultsDtos>().ReverseMap();


            CreateMap<AddResultsDtos, Results>()
    .ForMember
    (dest => dest.subOrdesrAnalycesResult,
    opt => opt.Ignore());


            CreateMap<UpdateResultsDtos,Results > ()
                .ForMember
                (dest=>dest.subOrdesrAnalycesResult,
                opt=>opt.Ignore());




            CreateMap<Categories, CategoriesDtos>().ReverseMap();


            ///Speciliazees

            CreateMap<Speciliazees, FindSpeciliazeesDtos>();

            CreateMap<AddSpeciliazeesDtos, Speciliazees>();

            CreateMap<UpdateSpeciliazeesDtos, Speciliazees >();


            CreateMap<Senders, SenderDto>().ReverseMap();
            CreateMap<DaliyNoteDto, DaliyNotes>().ReverseMap();
            CreateMap<AppointmentDto, Appointments>().ReverseMap();
            CreateMap<DevicesDto, Devices>().ReverseMap();
                
        }
    }
}