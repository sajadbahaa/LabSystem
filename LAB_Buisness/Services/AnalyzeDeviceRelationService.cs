using AutoMapper;
using AutoMapper.QueryableExtensions;
using LAB_Buisness.DTOs;
using LAB_Buisness.Interfaces;
using LAB_DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_Buisness.Services
{
    public class AnalyzeDeviceRelationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public AnalyzeDeviceRelationService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public async Task<IEnumerable<FindAnalyzeDeviceRelationDtos>> GetAllAsync()
        {
            return
            await _unitOfWork.DeviceAndAnalysisRelations
            .GetAllAsQueryable(true).Include(x => x.Device)
            .Include(x => x.Analysis)
            .ProjectTo<FindAnalyzeDeviceRelationDtos>
            (_mapper.ConfigurationProvider)
            .ToListAsync();
        }

        public async Task<FindAnalyzeDeviceRelationDtos?> GetByIdAsync(short id)
        {
            return await _unitOfWork.DeviceAndAnalysisRelations
                .GetAllAsQueryable(true)
                .Include(x => x.Device)
                .Include(x => x.Analysis)
                .Where(x => x.ID == id)
                .ProjectTo<FindAnalyzeDeviceRelationDtos>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(); // ✅ مهم: لإرجاع عنصر واحد فقط
        }


        public async Task<short?> AddAsync(AddAnalyzeDeviceRelationDtos dto)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                bool check = await _unitOfWork.DeviceAndAnalysisRelations.ExistsAsync(x => x.DeviceID == dto.DeviceID && x.AnalysisID == dto.AnalysisID);

                if (check) { await transaction.RollbackAsync(); return null; }

                var AnalyzeDevieRelation = _mapper.Map<DeviceAndAnalysisRelations>(dto);


                // add analysr 

                var res = await _unitOfWork.DeviceAndAnalysisRelations.AddAsync(AnalyzeDevieRelation);
                var result = await _unitOfWork.CommitAsync();
                await transaction.CommitAsync();

                return res.ID;
                //return res.ID; 
            }
            catch
            {
                await transaction.RollbackAsync();

                return null;
            }

        }

        public async Task<bool> UpdateAsync(UpdateAnalyzeRelationDtos dto, short id)
        {
            try
            {
                var existingEntity = await _unitOfWork.DeviceAndAnalysisRelations.GetAllAsQueryable(true).Include(x => x.Analysis).FirstOrDefaultAsync(x => x.ID == id);

                if (existingEntity == null) return false;

                _mapper.Map(dto, existingEntity.Analysis);

                await _unitOfWork.Analyces.UpdateAsync(existingEntity.Analysis);

                return await _unitOfWork.CommitAsync() > 0;
            }
            catch
            {
                return false;
            }


        }

        public async Task<bool> UpdateAsync(UpdateDeviceInfoRelationDtos dto, short id)
        {
            try
            {
                var existingEntity = await _unitOfWork.DeviceAndAnalysisRelations.GetAllAsQueryable(true).Include(x => x.Device).FirstOrDefaultAsync(x => x.ID == id);

                if (existingEntity == null) return false;

                _mapper.Map(dto, existingEntity.Device);

                await _unitOfWork.Devices.UpdateAsync(existingEntity.Device);


                return await _unitOfWork.CommitAsync() > 0;
            }
            catch
            {
                return false;
            }


        }

        public async Task<bool> UpdateAsync(ReplaceDeviceIDRelationDtos dto, short id)
        {
            try
            {
                var existingEntity = await _unitOfWork.DeviceAndAnalysisRelations.GetAllAsQueryable(true).FirstOrDefaultAsync(x => x.ID == id);

                if (existingEntity == null) return false;

                _mapper.Map(dto, existingEntity);

                await _unitOfWork.DeviceAndAnalysisRelations.UpdateAsync(existingEntity);
                
                return await _unitOfWork.CommitAsync() > 0;
            }
            catch
            {
                return false;
            }


        }

        public async Task<bool> ExistAnalzeAndDevieAsync(AddAnalyzeDeviceRelationDtos dto)
        {
            bool check = await _unitOfWork.DeviceAndAnalysisRelations.ExistsAsync(x => x.DeviceID == dto.DeviceID && x.AnalysisID == dto.AnalysisID);
            return check;
        }


        public async Task<bool> DeleteAsync(short id)
        {
            await _unitOfWork.DeviceAndAnalysisRelations.DeleteAsync(id);
            return await _unitOfWork.CommitAsync() > 0;
        }

        //public async Task<bool> ExistAsync(string name)
        //{
        //    var o = await _unitOfWork.Categories.FindAsync(c => c.CategoryName == name);
        //    return o != null;
        //}

    }
}
