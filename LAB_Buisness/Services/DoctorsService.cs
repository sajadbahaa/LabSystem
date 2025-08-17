using AutoMapper;
using AutoMapper.QueryableExtensions;
using LAB_Buisness.DTOs;
using LAB_Buisness.Interfaces;
using LAB_DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace LAB_Buisness.Services
{
    public class DoctorsService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public DoctorsService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<FindDoctorDto>> GetAllAsync(short NumPage = 1)
        {
            return await _unitOfWork.Doctors.GetAllAsQueryable()
                .Skip((NumPage - 1) * 20)
                .Take(20)
                .Select(x=>x.Person)
                .ProjectTo<FindDoctorDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<FindDoctorDto?> GetByIdAsync(int Id)
        {
            return await _unitOfWork.Doctors.GetAllAsQueryable(true)
                .Select(x=>x.Person)
                .Where(x => x.Doctor.DoctorID == Id)
                     .ProjectTo<FindDoctorDto>(_mapper.ConfigurationProvider)
                     .FirstOrDefaultAsync();
        }

        public async Task<short> AddOneAsync(DoctorsDto dto)
        {
            var Doc = _mapper.Map<Doctors>(dto);

            await _unitOfWork.Doctors.AddAsync(Doc);

            var result = await _unitOfWork.CommitAsync();
            if (result > 0)
            {
                return Doc.DoctorID;
            }
            return 0;
        }

        public async Task<bool> UpdateAsync(DoctorsDto dto)
        {

            var existing = await _unitOfWork.Doctors
                 .GetByIdAsync(dto.DoctorID);

            if (existing == null) return false;

            _mapper.Map(dto, existing);

            await _unitOfWork.Doctors.UpdateAsync(existing);

            var result = await _unitOfWork.CommitAsync();

            return result > 0;
        }

        public async Task<bool> DeleteAsync(short id)
        {
            var existingPatient = await _unitOfWork.Doctors
               .GetByIdAsync(id);
            if (existingPatient == null) return false;

            await _unitOfWork.Doctors.DeleteAsync(existingPatient.DoctorID);

            if (existingPatient.PersonID > 0)
            {
                await _unitOfWork.People.DeleteAsync(existingPatient.PersonID);
            }
            var result = await _unitOfWork.CommitAsync();
            return result > 0;
        }
    }
}