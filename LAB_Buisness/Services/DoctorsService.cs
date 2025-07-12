using AutoMapper;
using LAB_Buisness.DTOs;
using LAB_Buisness.Interfaces;
using LAB_DataAccess.Entities;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.Services
{
    public  class DoctorsService
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DoctorsService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DoctorsDto>> GetAllAsync()
        {
            var DoctorList = await _unitOfWork.Doctors.FindAllAsync(x => true, includes: ["Persons", "Specialties"]);
            return _mapper.Map<IEnumerable<DoctorsDto>>(DoctorList);
        }

        public async Task<DoctorsDto?> GetByIdAsync(int Id)
        {
            var Doctor = await _unitOfWork.Doctors.
                FindAsync(x => x.DoctorID == Id, includes: ["Persons", "Specialties"], true);
            if (Doctor == null)
                return null;
            return _mapper.Map<DoctorsDto>(Doctor);
        }

        public async Task<short> AddOneAsync(DoctorsDto dto)
        {
             var people = _mapper.Map<Peoples>(dto);
            await _unitOfWork.People.AddAsync(people);
            await _unitOfWork.CommitAsync();

            var Doctor = _mapper.Map<Doctors>(dto);
            Doctor.SpecialzeID = dto.SpeciliazeID;

            Doctor.PersonID = people.PersonID;
            

            Doctor.UserID = !string.IsNullOrEmpty(dto.UserID) ? dto.UserID : null;
            Doctor.SenderID = dto.SenderID > 0 ? dto.SenderID : null;
            Doctor.SpecialzeID = dto.SpeciliazeID;

            await _unitOfWork.Doctors.AddAsync(Doctor);
            await _unitOfWork.CommitAsync();

            return Doctor.DoctorID;
        }


        public async Task<bool> UpdateAsync(DoctorsDto dto)
        {
            // جلب بيانات المريض مع الشخص المرتبط به
            var existingDoctor = await _unitOfWork.Doctors
                .FindAsync(p => p.DoctorID == dto.DoctorID, includes: new[] { "Persons" });

            if (existingDoctor == null)
                return false;

            // تحديث بيانات الشخص
            if (existingDoctor.Persons != null)
            {
                existingDoctor.Persons.Name = dto.Name;
                existingDoctor.Persons.Age = dto.Age;
                existingDoctor.Persons.Gender = dto.Gender;
                existingDoctor.Persons.Phone = dto.Phone;
                existingDoctor.Persons.Address = dto.Address;
            }

            // تحديث بيانات المريض
            existingDoctor.SpecialzeID = dto.SpeciliazeID;

            existingDoctor.SenderID = dto.SenderID>0? dto.SenderID:null;
            existingDoctor.UserID = !string.IsNullOrEmpty(dto.UserID) ? dto.UserID : null;

            // حفظ كل التغييرات مرة واحدة
            await _unitOfWork.CommitAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(short id)
        {
            if (id <= 0)
                return false;

            var doctor = await _unitOfWork.Doctors.GetByIdAsync((ushort)id);
            if (doctor == null)
                return false;

            //await _unitOfWork.Doctors.DeleteAsync(id);

            // حذف الشخص المرتبط إذا موجود
            if (doctor.Persons != null)
            {
                await _unitOfWork.People.DeleteAsync(doctor.Persons.PersonID);
            }

            await _unitOfWork.CommitAsync();

            return true;
        }

    }
}
