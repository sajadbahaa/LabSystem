using AutoMapper;
using LAB_Buisness.DTOs;
using LAB_Buisness.Interfaces;
using LAB_DataAccess.Entities;

namespace LAB_Buisness.Services
{
    public class PatientService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public PatientService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PatientDto>> GetAllAsync()
        {
            var paientList = await _unitOfWork.Patients.FindAllAsync(x => true, includes: ["Persons", "BloodTypes"]);
            return _mapper.Map<IEnumerable<PatientDto>>(paientList);
        }

        public async Task<PatientDto?> GetByIdAsync(int Id)
        {
            var patient = await _unitOfWork.Patients.
                FindAsync(x => x.PatientID == Id, includes: ["Persons", "BloodTypes"], true);
            if (patient == null)
                return null;
            return _mapper.Map<PatientDto>(patient);
        }

        public async Task<int> AddOneAsync(PatientDto dto)
        {
            var people = _mapper.Map<Peoples>(dto);
            await _unitOfWork.People.AddAsync(people);
            await _unitOfWork.CommitAsync();

            var patient = _mapper.Map<Patients>(dto);
               patient.BloodTypeID = dto.BloodTypeID;
            
            patient.PersonID = people.PersonID; 
            await _unitOfWork.Patients.AddAsync(patient);
            await _unitOfWork.CommitAsync();

            return patient.PatientID;
        }


        public async Task<bool> UpdateAsync(PatientDto dto)
        {
            // جلب بيانات المريض مع الشخص المرتبط به
            var existingPatient = await _unitOfWork.Patients
                .FindAsync(p => p.PatientID == dto.PatientID, includes: new[] { "Persons" });
            
            if (existingPatient == null)
                return false;

            // تحديث بيانات الشخص
            if (existingPatient.Persons != null)
            {
                existingPatient.Persons.Name = dto.Name;
                existingPatient.Persons.Age = dto.Age;
                existingPatient.Persons.Gender = dto.Gender;
                existingPatient.Persons.Phone = dto.Phone;
                existingPatient.Persons.Address = dto.Address;
            }

            // تحديث بيانات المريض
            existingPatient.PatientCode = dto.PatientCode;
            existingPatient.BloodTypeID = dto.BloodTypeID;
            existingPatient.CreatedAt = dto.CreatedAt;

            // حفظ كل التغييرات مرة واحدة
            await _unitOfWork.CommitAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0)
                return false;

            var patient = await _unitOfWork.Patients.GetByIdAsync(id);
            if (patient == null)
                return false;

            // حذف المريض أولًا
            await _unitOfWork.Patients.DeleteAsync(id);

            // حذف الشخص المرتبط إذا موجود
            if (patient.Persons != null)
            {
                await _unitOfWork.People.DeleteAsync(patient.Persons.PersonID);
            }

            await _unitOfWork.CommitAsync();

            return true;
        }



    }
}
