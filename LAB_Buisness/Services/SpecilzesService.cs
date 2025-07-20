using AutoMapper;
using LAB_Buisness.DTOs;
using LAB_Buisness.Interfaces;
using LAB_DataAccess.Entities;

namespace LAB_Buisness.Services
{
    public class SpecilzesService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SpecilzesService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SpeciliazeesDtos>> GetAllAsync()
        {
            var SpecilzesEntities = await _unitOfWork.Specilaze.GetAllAsync();
            return _mapper.Map<IEnumerable<SpeciliazeesDtos>>(SpecilzesEntities);
        }

        public async Task<SpeciliazeesDtos?> GetByIdAsync(short id)
        {
            var SpecilzeEntity = await _unitOfWork.Specilaze.GetByIdAsync(id);

            return SpecilzeEntity == null ? null : _mapper.Map<SpeciliazeesDtos>(SpecilzeEntity);
        }

        public async Task<short?> AddAsync(SpeciliazeesDtos dto)
        {
            var entity = _mapper.Map<Speciliazees>(dto);

            await _unitOfWork.Specilaze.AddAsync(entity);
            await _unitOfWork.CommitAsync();

            return entity.SpeciliazeID;
        }

        public async Task<bool> UpdateAsync(SpeciliazeesDtos dto, short id)
        {
            var existingEntity = await _unitOfWork.Specilaze.GetByIdAsync(id);

            if (existingEntity == null) return false;
            _mapper.Map(dto, existingEntity);

            await _unitOfWork.Specilaze.UpdateAsync(existingEntity);
            await _unitOfWork.CommitAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(short id)
        {
            bool ISpecialzeIDExist = await _unitOfWork.Specilaze.ExistsAsync(i => i.SpeciliazeID == id);

            if (!ISpecialzeIDExist) return false;

            await _unitOfWork.Specilaze.DeleteAsync(id);

            return await _unitOfWork.CommitAsync() > 0;
        }

        //public async Task<bool> ExistAsync(string name)
        //{
        //    var o = await _unitOfWork.Categories.FindAsync(c => c.CategoryName == name);
        //    return o != null;
        //}

    }
}