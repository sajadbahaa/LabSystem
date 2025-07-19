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
    public class CategoriesService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CategoriesService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public async Task<IEnumerable<CategoriesDtos>> GetAllAsync()
        {

            var CategoriesEntities = await _unitOfWork.Categories.GetAllAsync();

            // تحويل الكيانات إلى DTOs باستخدام AutoMapper
            var categoriesDtos = _mapper.Map<IEnumerable<CategoriesDtos>>(CategoriesEntities);

            return categoriesDtos;
        }

        public async Task<CategoriesDtos?> GetByIdAsync(short id)
        {
            var CategoryEntity = await _unitOfWork.Categories.GetByIdAsync(id);
            if (CategoryEntity == null)
                return null;

            return CategoryEntity==null?null: _mapper.Map<CategoriesDtos>(CategoryEntity);
        }

        public async Task<short?> AddAsync(CategoriesDtos dto)
        {
            try
            {
                var entity = _mapper.Map<Categories>(dto);

                await _unitOfWork.Categories.AddAsync(entity);
                await _unitOfWork.CommitAsync();

                return entity.CategoryID;
            }
            catch
            {
                return null;
            }

        }

        public async Task<bool> UpdateAsync(CategoriesDtos dto,short id)
        {
            try
            {
                var existingEntity = await _unitOfWork.Categories.GetByIdAsync(id);

                if (existingEntity == null) return false;
                _mapper.Map(dto, existingEntity);

                await _unitOfWork.Categories.UpdateAsync(existingEntity);
                await _unitOfWork.CommitAsync();

                return true;
            }
            catch
            {
                return false;
            }
 
            
        }

        public async Task<bool> DeleteAsync(short id)
        {
            if (id <= 0)
                return false;

             await _unitOfWork.Categories.DeleteAsync(id);
            return await _unitOfWork.CommitAsync()>0;
        }

        //public async Task<bool> ExistAsync(string name)
        //{
        //    var o = await _unitOfWork.Categories.FindAsync(c => c.CategoryName == name);
        //    return o != null;
        //}

    }
}
