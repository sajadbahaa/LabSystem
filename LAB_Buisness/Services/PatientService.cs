using AutoMapper;
using AutoMapper.QueryableExtensions;
using LAB_Buisness.DTOs;
using LAB_Buisness.Interfaces;
using LAB_DataAccess.Data;
using LAB_DataAccess.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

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

        public async ValueTask<List<PatientDto>?> GetAllAsync(byte pageNumber, byte pageView)
        {
           // _mapper.ConfigurationProvider.AssertConfigurationIsValid();

            return await _unitOfWork.Patients.GetAllAsQueryable(true)
                 .ProjectTo<PatientDto>(_mapper.ConfigurationProvider)
                         .Skip((pageNumber - 1) * pageView)
                         .Take(pageView)
                         .ToListAsync();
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

            if (!string.IsNullOrEmpty(dto.SenderName))
            {
                var existingSender = await _unitOfWork
                    .Senders
                    .FindAsync(s => s.SenderName == dto.SenderName);

                if (existingSender != null)
                {
                    patient.SenderID = existingSender.SenderID;
                }
                else
                {
                    // غير موجودة: نضيف جهة جديدة
                    var newSender = new Senders
                    {
                        SenderName = dto.SenderName
                    };
                    patient.Senders = newSender;
                }
            }
            else
            {
                patient.SenderID = null;
            }

            await _unitOfWork.Patients.AddAsync(patient);
            var result = await _unitOfWork.CommitAsync();

            return result > 0 ? patient.PatientID : -1;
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