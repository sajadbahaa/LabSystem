using AutoMapper;
using AutoMapper.QueryableExtensions;
using LAB_Buisness.DTOs;
using LAB_Buisness.Interfaces;
using LAB_DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using static LAB_Buisness.Exceptions.CustomExceptions;

namespace LAB_Buisness.Services
{
    public class PatientService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<PatientService> _logger;
        public PatientService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<PatientService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<FindPatientDto>> GetAllAsync()
        {
            return await 
                _unitOfWork.Patients.GetAllAsQueryable(true)
            .Include(x=>x.Person)
            .ProjectTo<FindPatientDto>(_mapper.ConfigurationProvider)
            .ToListAsync();
        }

        public async Task<FindPatientDto?> GetByIdAsync(int id)
        {
            try
            {
                  return await _unitOfWork.Patients
                    .GetAllAsQueryable(true).Include(x => x.Person)
                    .Where(x => x.PatientID == id)
                    .ProjectTo<FindPatientDto>(_mapper.ConfigurationProvider)
                    .SingleOrDefaultAsync();
                 
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError("An Invalid Patient in GetByIdAsync: {Message}", ex.Message);
                return null;
            }
        }

        public async Task<int> AddOneAsync(AddPatientDto dto)
        {
            await using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                // 1. إضافة الشخص أولاً
                var person = _mapper.Map<People>(dto.AddPeople);
                await _unitOfWork.People.AddAsync(person);

                // نحتاج نحفظ التغييرات عشان يتم توليد الـ PersonID
                await _unitOfWork.CommitAsync();

                // 2. إضافة المريض وربطه بالـ PersonID اللي تولد
                var patient = _mapper.Map<Patients>(dto);
                patient.PersonID = person.PersonID;

                await _unitOfWork.Patients.AddAsync(patient);

                // 3. نحفظ التغييرات مرة ثانية
                await _unitOfWork.CommitAsync();
                await transaction.CommitAsync();

                return patient.PatientID;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return 0;
            }
        }
                

        public async Task<bool> UpdateAsync(UpdatePatientDto dto , int Id)
        {
            var existingPatient = await _unitOfWork.Patients
                .GetByIdAsync(Id);

            if (existingPatient == null) return false;

            _mapper.Map(dto, existingPatient);

            await _unitOfWork.Patients.UpdateAsync(existingPatient);
            
            var result = await _unitOfWork.CommitAsync();

            return result > 0;
        }

        public async Task<bool> UpdateAsync(UpdatePatientPersonDto dto, int Id)
        {
            var existingPatient = await _unitOfWork.Patients.GetAllAsQueryable(true).
                Include(x => x.Person).FirstOrDefaultAsync(x => x.PatientID == Id);

            if (existingPatient == null) return false;

            _mapper.Map(dto.UpdatePeople,existingPatient.Person);

            await _unitOfWork.People.UpdateAsync(existingPatient.Person);

            return await (_unitOfWork.CommitAsync()) >0;
                    }


        public async Task<bool> DeleteAsync(int id)
        {

            await using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                if (id <= 0) return false;

                int personID = await _unitOfWork.Patients
                    .GetAllAsQueryable(true)
                    .Where(x => x.PatientID == id)
                    .Select(x => x.PersonID)
                    .FirstOrDefaultAsync();


                if (personID == 0)
                {
                    await transaction.RollbackAsync();
                    return false;
                }


                await _unitOfWork.Patients.DeleteAsync(id);
                await _unitOfWork.CommitAsync();

                await _unitOfWork.People.DeleteAsync(personID);
                await _unitOfWork.CommitAsync();


                await transaction.CommitAsync();
                return true;

            }
            catch
            {
                await transaction.RollbackAsync();
                return false;
            }


        }

        public async Task<int> GetCountAsync()
        {
            return await _unitOfWork.Patients.CountAsync();
        }
    }
}
