using AutoMapper;
using AutoMapper.QueryableExtensions;
using LAB_Buisness.DTOs;
using LAB_Buisness.Interfaces;
using LAB_DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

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

        public async Task<List<PatientDto>?> GetAllAsync(byte pageNumber,byte pageView)
        {
            var list = await _unitOfWork.Patients.GetAllAsQueryable(true).
                    Skip((pageNumber-1 ) *pageView ).Take(pageView).Include(x=>x.Person)
                    .ProjectTo<PatientDto>(_mapper.ConfigurationProvider)
                    .ToListAsync();
                return list.Count==0?null:list;
        }

        public async Task<PatientDto?> GetByIdAsync(int id)
        {
            return await _unitOfWork.Patients
              .GetAllAsQueryable(true).Include(x => x.Person)
              .Where(x => x.PatientID == id)
              .ProjectTo<PatientDto>(_mapper.ConfigurationProvider)
              .SingleOrDefaultAsync();
        }

        public async Task<int> AddOneAsync(PatientDto dto)
        {
            var patient = _mapper.Map<Patients>(dto);
            // إضافة المريض
            await _unitOfWork.Patients.AddAsync(patient);
            // حفظ التغييرات
            var result = await _unitOfWork.CommitAsync();
            if (result > 0)
            {
                return patient.PatientID;
            }
            return 0;
        }
        public async Task<bool> UpdateAsync(PatientDto dto)
        {
            var existingPatient = await _unitOfWork.Patients
                .GetByIdAsync(dto.PatientID);

            if (existingPatient == null) return false;

            _mapper.Map(dto, existingPatient);

            await _unitOfWork.Patients.UpdateAsync(existingPatient);
            
            var result = await _unitOfWork.CommitAsync();

            return result > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existingPatient = await _unitOfWork.Patients
                .GetByIdAsync(id);
            if (existingPatient == null) return false;
            // حذف المريض
            await _unitOfWork.Patients.DeleteAsync(existingPatient.PatientID);
            // حذف الشخص المرتبط بالمريض
            if (existingPatient.PersonID > 0)
            {
                var person = await _unitOfWork.People.GetByIdAsync(existingPatient.PersonID);
                if (person != null)
                {
                    await _unitOfWork.People.DeleteAsync(person.PersonID);
                }
            }
            var result = await _unitOfWork.CommitAsync();
            return result > 0;
        }

        public async Task<int> GetCountAsync()
        {
            return await _unitOfWork.Patients.CountAsync();
        }

        public async Task<PatientDto?> GetByNameAsync(string name)
        {
            return await _unitOfWork.Patients
              .GetAllAsQueryable(true).Include(x => x.Person)
              .Where(x => x.Person.Name == name)
              .ProjectTo<PatientDto>(_mapper.ConfigurationProvider)
              .SingleOrDefaultAsync();
        }
    }
}