using AutoMapper;
using LAB_Buisness.DTOs;
using LAB_Buisness.Interfaces;
using LAB_DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.Services
{
    public  class CategoriesService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public   CategoriesService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public async Task<IEnumerable<FindCategoriesDtos>> GetAllAsync()
        {

            var CategoriesEntities = await _unitOfWork.Categories.GetAllAsync();

            // تحويل الكيانات إلى DTOs باستخدام AutoMapper
            var categoriesDtos = _mapper.Map<IEnumerable<FindCategoriesDtos>>(CategoriesEntities);

            return categoriesDtos;
        }

        public async Task<FindCategoriesDtos?> GetByIdAsync(ushort id)
        {
            var CategoryEntity = await _unitOfWork.Categories.GetByIdAsync(id);
            if (CategoryEntity == null)
                return null;

            return _mapper.Map<FindCategoriesDtos>(CategoryEntity);
        }

        public async Task<ushort ?> AddAsync(AddCategoriesDtos dto)
        {
            // تحويل DTO إلى كيان



            var entity = _mapper.Map<Categories>(dto);

            await _unitOfWork.Categories.AddAsync(entity);
            await _unitOfWork.CommitAsync();

            return entity.CategoryID;
        }

        public async Task<bool> UpdateAsync(UpdateCategoriesDto dto,ushort CategoryID)
        {

            var categoryExists = await ExistAsync(dto.CategoryName);
            if (categoryExists)
                return false;

            var existingEntity = await _unitOfWork.Categories.GetByIdAsync(CategoryID);
            if (existingEntity == null)
                return false;

            // تحديث الحقول من dto إلى الكيان الموجود
            _mapper.Map(dto, existingEntity);

            await _unitOfWork.Categories.UpdateAsync(existingEntity);
            await _unitOfWork.CommitAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(ushort id)
        {
            if (id <= 0)
                return false;

            var existingCategory = await _unitOfWork.Categories.GetByIdAsync(id);
            if (existingCategory == null)
                return false;


                await _unitOfWork.Categories.DeleteAsync(id);
            await _unitOfWork.CommitAsync();

            return true;
        }

        public async Task<bool> ExistAsync(string name)
        {
var o = await _unitOfWork.Categories.FindAsync(c => c.CategoryName == name);
            return o != null;
        }

    }
}
