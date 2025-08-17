
using AutoMapper;
using AutoMapper.QueryableExtensions;
using LAB_Buisness.DTOs;
using LAB_Buisness.Interfaces;
using LAB_DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace LAB_Buisness.Services
{
    public class DeviceAndAnalysisService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DeviceAndAnalysisService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async ValueTask<IEnumerable<DeviceAndAnalysisDto>> GetAllAsync()
        {
             return await _unitOfWork.DeviceAndAnalysisRelations
                .GetAllAsQueryable(true)
                .ProjectTo<DeviceAndAnalysisDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async ValueTask<DeviceAndAnalysisDto?> GetByIdAsync(short id)
        {
            return await _unitOfWork.DeviceAndAnalysisRelations
                .GetAllAsQueryable(true)
                .Where(r => r.ID == id)
                .ProjectTo<DeviceAndAnalysisDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }

        public async ValueTask<short?> AddAsync(DeviceAndAnalysisDto dto)
        {
            var d = _mapper.Map<DeviceAndAnalysisRelations>(dto);
            var result = await _unitOfWork.DeviceAndAnalysisRelations.AddAsync(d);
            if (result == null)
            {
                return null;
            }
            await _unitOfWork.CommitAsync();
            return result.ID;
        }

        public async ValueTask<bool> UpdateAsync(DeviceAndAnalysisDto dto)
        {
            var existingRelation = await _unitOfWork.DeviceAndAnalysisRelations
                .GetAllAsQueryable(true)
                .FirstOrDefaultAsync(r => r.ID == dto.ID);
            if (existingRelation == null)
            {
                return false;
            }
            _mapper.Map(dto, existingRelation);
            await _unitOfWork.DeviceAndAnalysisRelations.UpdateAsync(existingRelation);
            await _unitOfWork.CommitAsync();
            return true;
        }

        public async ValueTask<bool> DeleteAsync(short id)
        {
            var existingRelation = await _unitOfWork.DeviceAndAnalysisRelations
                .GetAllAsQueryable(true)
                .FirstOrDefaultAsync(r => r.ID == id);
            if (existingRelation == null)
            {
                return false;
            }
            await _unitOfWork.DeviceAndAnalysisRelations.DeleteAsync(existingRelation.ID);
            await _unitOfWork.CommitAsync();
            return true;
        }
    }
}