using AutoMapper;
using AutoMapper.QueryableExtensions;
using LAB_Buisness.DTOs;
using LAB_Buisness.Interfaces;
using LAB_DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using static LAB_Buisness.Exceptions.CustomExceptions;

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
            return await _unitOfWork.Patients.GetAllAsQueryable(true)
                .Include(u => u.User)
            .ProjectTo<PatientDto>(_mapper.ConfigurationProvider).ToListAsync();
        }

        public async Task<PatientDto?> GetByIdAsync(int id)
        {
           return await _unitOfWork.Patients.GetAllAsQueryable(true)
                .Include(u => u.User)
                .ProjectTo<PatientDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(p => p.PatientID == id);
        }

        public async Task<int> AddOneAsync(PatientDto dto)
        {
            var patient = _mapper.Map<Patients>(dto);
            await _unitOfWork.Patients.AddAsync(patient);
            await _unitOfWork.CommitAsync();
            return patient.PatientID;
        }

        public async Task<bool> UpdateAsync(PatientDto dto)
        {
            var existingPatient = await _unitOfWork.Patients.GetByIdAsync(dto.PatientID)
                ?? throw new NotFoundException("المريض غير موجود");

            _mapper.Map(dto, existingPatient); 

            var result = await _unitOfWork.CommitAsync();

            return result > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0)
                return false;

            var patient = await _unitOfWork.Patients.GetByIdAsync(id)
                ?? throw new NotFoundException("المريض غير موجود");
            await _unitOfWork.Patients.DeleteAsync(id);

            int result = await _unitOfWork.CommitAsync();
            return result > 0;
        }

        public async Task<int> GetCountAsync()
        {
            return await _unitOfWork.Patients.CountAsync();
        }
    }
}
