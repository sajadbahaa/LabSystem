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
    public class SpecilzesService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SpecilzesService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public async Task<IEnumerable<SpeciliazeesDtos>> GetAllAsync()
        {
            var SpecilzesEntities = await _unitOfWork.Specilaze.GetAllAsync();
            return _mapper.Map<IEnumerable<SpeciliazeesDtos>>(SpecilzesEntities);
        }

        public async Task<SpeciliazeesDtos?> GetByIdAsync(short id)
        {
            var SpecilzeEntity = await _unitOfWork.Specilaze.GetByIdAsync(id);
            if (SpecilzeEntity == null)
                return null;

            return SpecilzeEntity == null?null: _mapper.Map<SpeciliazeesDtos>(SpecilzeEntity);
        
        }

        public async Task<short?> AddAsync(SpeciliazeesDtos dto)
        {
            try
            {
                var entity = _mapper.Map<Speciliazees>(dto);

                await _unitOfWork.Specilaze.AddAsync(entity);
                await _unitOfWork.CommitAsync();

                return entity.SpeciliazeID;
            }
            catch
            {
                return null;
            }

        }

 public async Task<bool> UpdateAsync(SpeciliazeesDtos dto,short id)
        {
            try
            {
                var existingEntity = await _unitOfWork.Specilaze.GetByIdAsync(id);

                if (existingEntity == null) return false;
                _mapper.Map(dto, existingEntity);

                await _unitOfWork.Specilaze.UpdateAsync(existingEntity);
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
            try
            {
                bool ISpecialzeIDExist = await _unitOfWork.Specilaze.ExistsAsync(i => i.SpeciliazeID == id);

                if (!ISpecialzeIDExist) return false;

                bool IsSpecilazeIDExistInDoctor = await _unitOfWork.Doctors.ExistsAsync(s => s.SpecialzeID  == id);

                if (IsSpecilazeIDExistInDoctor) return false;

                await _unitOfWork.Specilaze.DeleteAsync(id);

                return await _unitOfWork.CommitAsync() > 0;

            }
            catch
            {
                return false;
            }

        }

        //public async Task<bool> ExistAsync(string name)
        //{
        //    var o = await _unitOfWork.Categories.FindAsync(c => c.CategoryName == name);
        //    return o != null;
        //}

    }
}
