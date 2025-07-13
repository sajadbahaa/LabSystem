using AutoMapper;
using LAB_Buisness.DTOs;
using LAB_Buisness.Interfaces;
using LAB_DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.Services
{
    public  class SpeciliazeesService
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SpeciliazeesService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public async Task<IEnumerable<SpeciliazeesDtos>> GetAllAsync()
        {

            var SpeciliazeEntities = await _unitOfWork.Speciliazees.GetAllAsync();

            // تحويل الكيانات إلى DTOs باستخدام AutoMapper
            var speciliazeesDtos = _mapper.Map<IEnumerable<SpeciliazeesDtos>>(SpeciliazeEntities);

            return speciliazeesDtos;
        }

        // مثال: جلب شخص واحد بواسطة المعرف
        public async Task<SpeciliazeesDtos?> GetByIdAsync(ushort id)
        {
            var SpeciliazeEntity = await _unitOfWork.Speciliazees.GetByIdAsync(id);
            if (SpeciliazeEntity == null)
                return null;

            return _mapper.Map<SpeciliazeesDtos>(SpeciliazeEntity);
        }

        // إضافة شخص جديد
        public async Task<ushort?> AddAsync(SpeciliazeesDtos dto)
        {
            var categoryExists = await ExistAsync(dto.Name);
            if (categoryExists)
                return null;
            // تحويل DTO إلى كيان
            var entity = _mapper.Map<Speciliazees>(dto);

            await _unitOfWork.Speciliazees.AddAsync(entity);
            await _unitOfWork.CommitAsync();

            return entity.SpeciliazeID;
        }

        private async Task<bool> ExistAsync(string name)
         {
            var exist = await _unitOfWork.Speciliazees.FindAsync(x => x.Name == name);
            return exist!=null? true:  false;
        }

        // تحديث بيانات شخص
        public async Task<bool> UpdateAsync(SpeciliazeesDtos dto)
        {
            var categoryExists = await ExistAsync(dto.Name);
            if (categoryExists)
                return false;

            var existingEntity = await _unitOfWork.Speciliazees.GetByIdAsync(dto.SpeciliazeID);
            if (existingEntity == null)
                return false;

            // تحديث الحقول من dto إلى الكيان الموجود
            _mapper.Map(dto, existingEntity);

            await _unitOfWork.Speciliazees.UpdateAsync(existingEntity);
            await _unitOfWork.CommitAsync();

            return true;
        }

        // حذف شخص
        public async Task<bool> DeleteAsync(ushort id)
        {
            if (id <= 0)
                return false;
            
            var existingSpeacilze = await _unitOfWork.Speciliazees.GetByIdAsync(id);
            if (existingSpeacilze == null)
                return false;


                await _unitOfWork.Speciliazees.DeleteAsync(id);
            await _unitOfWork.CommitAsync();

            return true;
        }

    }
}
