using AutoMapper;
using LAB_Buisness.DTOs;
using LAB_Buisness.Interfaces;
using LAB_DataAccess.Entities;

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
            var DoctorList = await _unitOfWork.Doctors.
                FindAllAsync(x => true, includes: ["Persons", "Specialties"],asNoTracking: true);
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
            var existingDoctor = await _unitOfWork.Doctors
                .FindAsync(d => d.DoctorID == dto.DoctorID, includes: ["Persons"]);

            if (existingDoctor == null)
                return false;

            _mapper.Map(dto, existingDoctor);

            if (existingDoctor.Persons != null)
                _mapper.Map(dto, existingDoctor.Persons);

            var result = await _unitOfWork.CommitAsync();

            return result > 0;
        }

        public async Task<bool> DeleteAsync(short id)
        {
            if (id <= 0)
                return false;

            var doctor = await _unitOfWork.Doctors.GetByIdAsync(id);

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