using AutoMapper;
using LAB_Buisness.DTOs;
using LAB_Buisness.Interfaces;
using LAB_DataAccess.Entities;

namespace LAB_Buisness.Services
{
    public class ResultsService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;


        public ResultsService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ResultsDto>> GetAllAsync()
        {
            var result = await _unitOfWork.Results.GetAllAsync(true);

            return _mapper.Map<IEnumerable<ResultsDto>>(result);
        }

        public async Task<ResultsDto?> GetByIdAsync(int id)
        {
            var resultEntity = await _unitOfWork.Results.GetByIdAsync(id);
           
            return resultEntity == null ? null : _mapper.Map<ResultsDto>(resultEntity);
        }

        public async Task<int> AddAsync(ResultsDto dto)
        {
            var entity = _mapper.Map<Results>(dto);

            await _unitOfWork.Results.AddAsync(entity);
            await _unitOfWork.CommitAsync();

            return entity.ResultID;
        }

        public async Task<bool> UpdateAsync(ResultsDto dto)
        {
            var existingEntity = await _unitOfWork.Results.GetByIdAsync(dto.ResultID);
            if (existingEntity == null)
                return false;

            _mapper.Map(dto, existingEntity);

            await _unitOfWork.Results.UpdateAsync(existingEntity);
            await _unitOfWork.CommitAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0)
                return false;

            var existingResult = await _unitOfWork.Results.GetByIdAsync(id);
            if (existingResult == null)
                return false;


            await _unitOfWork.Results.DeleteAsync(id);
            await _unitOfWork.CommitAsync();

            return true;
        }

        public async Task<List<int>> AddRangeAsync(List<ResultsDto> dtos)
        {
            var entities = _mapper.Map<List<Results>>(dtos);
            await _unitOfWork.Results.AddRangeAsync(entities);
            await _unitOfWork.CommitAsync();
            return [.. entities.Select(e => e.ResultID)];
        }

    }
}
