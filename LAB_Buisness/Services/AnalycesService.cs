
using AutoMapper;
using AutoMapper.QueryableExtensions;
using LAB_Buisness.DTOs;
using LAB_Buisness.Interfaces;
using LAB_DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using static LAB_Buisness.Exceptions.CustomExceptions;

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

        public async Task<IEnumerable<FindAnalycesDto>> GetAllAsync()
        {
            return await _unitOfWork.Analyces.GetAllAsQueryable(true)
              .ProjectTo<FindAnalycesDto>(_mapper.ConfigurationProvider).ToListAsync();
        }

        public async Task<FindAnalycesDto?> GetByIdAsync(int id)
        {
              return await _unitOfWork.Analyces.GetAllAsQueryable(true)
                .Include(x=>x.Categories)
                .Where(x => x.AnalyssisID == id)
                .ProjectTo<FindAnalycesDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }

        public async Task<int?> AddAsync( AnalycesDto dto)
        {            
            var entity = _mapper.Map<Analyces>(dto);
            await _unitOfWork.Analyces.AddAsync(entity);
            await _unitOfWork.CommitAsync();
            return entity.AnalyssisID;
        }

        public async Task<bool> UpdateAsync(AnalycesDto dto,int id)
        {
            var existingAnalyzes = await _unitOfWork.Analyces.GetByIdAsync(id);
            if (existingAnalyzes is null)
                return false;

           _mapper.Map(dto, existingAnalyzes);

            var result = await _unitOfWork.CommitAsync();
            return result > 0;
        }

        private async Task<bool> ExistAsync(string name)
        {
            var exist = await _unitOfWork.Analyces.FindAsync(x => x.AnylysisName == name);
            return exist != null;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            
           await _unitOfWork.Analyces.DeleteAsync(id);

            int result = await _unitOfWork.CommitAsync();

            return result > 0;
        }
    }
}
