using AutoMapper;
using LAB_Buisness.DTOs;
using LAB_Buisness.Interfaces;
using LAB_DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using AutoMapper.QueryableExtensions;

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
            var query = _unitOfWork.Patients.GetAllAsQueryable(true);
            return await query.ProjectTo<PatientDto>(_mapper.ConfigurationProvider).ToListAsync();
        }

        public async Task<PatientDto?> GetByIdAsync(int id)
        {
            var query = _unitOfWork.Patients.GetAllAsQueryable(true);

            var dto =await query.Where(x => x.PatientID == id)
                .ProjectTo<PatientDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();

            return  dto;
        }

        //public async Task<int> AddOneAsync(PatientDto dto)
        //{
        //    var people = _mapper.Map<Peoples>(dto);
        //    await _unitOfWork.People.AddAsync(people);

        //    var patient = _mapper.Map<Patients>(dto);
        //    patient.PersonID = people.PersonID;
        //    await _unitOfWork.Patients.AddAsync(patient);

        //    await _unitOfWork.CommitAsync();

        //    return patient.PatientID;

        //}
        public async Task<int?> AddOneAsync(PatientDto dto)
        {
            // 👇 بدء المعاملة
            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                // إضافة الشخص
                var people = _mapper.Map<Peoples>(dto);
                await _unitOfWork.People.AddAsync(people);

                await _unitOfWork.CommitAsync();

                // إضافة المريض وربط الـ FK
                var patient = _mapper.Map<Patients>(dto);
                patient.PersonID = people.PersonID;
                await _unitOfWork.Patients.AddAsync(patient);

                // حفظ كل التغييرات مرة واحدة
                await _unitOfWork.CommitAsync();

                // تأكيد المعاملة
                await transaction.CommitAsync();

                return patient.PatientID;
            }
            catch
            {
                // في حال الخطأ يتم التراجع عن المعاملة
                await transaction.RollbackAsync();
                return null;
            }
        }


        public async Task<bool> UpdateAsync(PatientDto dto)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
                try
            {
                var existingPatient = await _unitOfWork.Patients
             .FindAsync(p => p.PatientID == dto.PatientID, includes: ["Persons"]);

                if (existingPatient == null)
                    return false;

                _mapper.Map(dto, existingPatient);

                if (existingPatient.Persons != null)
                    _mapper.Map(dto, existingPatient.Persons);
                await _unitOfWork.Patients.UpdateAsync(existingPatient);
                await _unitOfWork.CommitAsync();

                await transaction.CommitAsync();
                return true;

            }
            catch
            {
                return false;
            }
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

        public async Task<int> GetCountAsync()
        {
            return await _unitOfWork.Patients.CountAsync();
        }
    }
}
