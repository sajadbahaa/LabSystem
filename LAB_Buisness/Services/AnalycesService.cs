
using AutoMapper;
using AutoMapper.QueryableExtensions;
using LAB_Buisness.DTOs;
using LAB_Buisness.Interfaces;
using LAB_DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace LAB_Buisness.Services
{
    public class AnalycesService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public AnalycesService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<AnalycesDto>> GetAllAsync()
        {
            var analyces = _unitOfWork.Analyces.GetAllAsQueryable(true);
            return await analyces.ProjectTo<AnalycesDto>(_mapper.ConfigurationProvider).ToListAsync();

        }

        public async Task<AnalycesDto?> GetByIdAsync(int id)
        {
            var analyces = _unitOfWork.Analyces.GetAllAsQueryable(true);
            
            var dto = await analyces
                .Where(x => x.AnalyssisID == id)
                .ProjectTo<AnalycesDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
            return dto;
        }

        public async Task<int?> AddAsync(AnalycesDto dto)
        {
            bool IsNameRepeated = await ExistAsync(dto.AnylysisName);

            if (IsNameRepeated) return null;

            var entity = _mapper.Map<Analyces>(dto);
            await _unitOfWork.Analyces.AddAsync(entity);
            await _unitOfWork.CommitAsync();
            return entity.AnalyssisID;
        }

        public async Task<bool> UpdateAsync(AnalycesDto dto)
        {
            // التحقق من أن ID التحليل موجود
            bool IsNameRepeated = await ExistAsync(dto.AnylysisName);

            if (IsNameRepeated) return false;


            var existingAnalyzes = await _unitOfWork.Analyces.GetByIdAsync(dto.AnalyssisID);
            if (existingAnalyzes is null)
                return false;

           _mapper.Map(dto, existingAnalyzes);

            var result = await _unitOfWork.CommitAsync();

            return result > 0;
        }

        private async Task<bool> ExistAsync(string name)
        {
            var exist = await _unitOfWork.Analyces.FindAsync(x => x.AnylysisName == name);
            return exist != null ? true : false;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var existingAnalyzes = await _unitOfWork.Analyces.GetByIdAsync(id);
            if (existingAnalyzes == null)
                return false;

           await _unitOfWork.Analyces.DeleteAsync(existingAnalyzes.AnalyssisID);

            int result = await _unitOfWork.CommitAsync();

            return result > 0;
        }
    }
}
