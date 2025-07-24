
using AutoMapper;
using AutoMapper.QueryableExtensions;
using LAB_Buisness.DTOs;
using LAB_Buisness.Interfaces;
using LAB_DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using static LAB_Buisness.Exceptions.CustomExceptions;

namespace LAB_Buisness.Services
{
    public class AnalycesPatientsService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public AnalycesPatientsService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<AnalzePatientDtos>> GetAllAsync()
        {
            return await _unitOfWork.AnalycesPatients.GetAllAsQueryable(true)
              .ProjectTo<AnalzePatientDtos>(_mapper.ConfigurationProvider).ToListAsync();
        }

        public async Task<AnalzePatientDtos?> GetByIdAsync(int id)
        {
            return await _unitOfWork.AnalycesPatients.GetAllAsQueryable(true)
              .Where(x => x.AnylisePatientID == id)
              .ProjectTo<AnalzePatientDtos>(_mapper.ConfigurationProvider)
              .FirstOrDefaultAsync();
        }

        //public async Task<int?> AddResultListAsync( AnalycesDto dto)
        //{            
        //    var entity = _mapper.Map<Analyces>(dto);
        //    await _unitOfWork.Analyces.AddResultListAsync(entity);
        //    await _unitOfWork.CommitAsync();
        //    return entity.AnalyssisID;
        //}

        public async Task<bool> UpdateAnalzeForAnalyzePatientAsync(ReplaceAnalzePatientDtos dto,int id)
        {
            var existingAnalyzesPatient = await _unitOfWork.SubOrderAnalycesPatients
                .GetAllAsQueryable(true).Include(x=>x.AnalycesPatients)
                .FirstOrDefaultAsync(x=>x.SubOrderAnalycePatientID == id);
            if (existingAnalyzesPatient is null)
                return false;


           _mapper.Map(dto, existingAnalyzesPatient.AnalycesPatients);

            await _unitOfWork.AnalycesPatients.UpdateAsync(existingAnalyzesPatient.AnalycesPatients);
            
            return await _unitOfWork.CommitAsync() > 0;
        }

        private async Task<int?> _AddAnalyzePatientAsync(AnalzePatientDtos dto)
        {
            try
            {

                var entity = _mapper.Map<AnalycesPatients>(dto);

                await _unitOfWork.AnalycesPatients.AddAsync(entity);


                if (await _unitOfWork.CommitAsync() == 0)
                {
                    return null;
                }

                return entity.AnylisePatientID;
            }
            catch
            {
                return null;
            }
        }

        public async Task<int?> AddSubOrderAnalyzePatientAsync(AnalzePatientDtos dto, int OrderID)
        {
            using var transaction =  await _unitOfWork.BeginTransactionAsync();

                int? AnalyzePatientID = await _AddAnalyzePatientAsync(dto);

                if (AnalyzePatientID == null) { await transaction.RollbackAsync(); return null; }

                var SubOrder = new SubOrderAnalycesPatients { OrderID = OrderID, PatientAnaliseID = AnalyzePatientID.Value };

                await _unitOfWork.SubOrderAnalycesPatients.AddAsync(SubOrder);

                if (await _unitOfWork.CommitAsync() == 0) { await transaction.RollbackAsync(); return null; }

                await transaction.CommitAsync();
                return AnalyzePatientID.Value;


        }

        private async Task<bool> ExistAsync(string name)
        {
            var exist = await _unitOfWork.Analyces.FindAsync(x => x.AnylysisName == name);
            return exist != null;
        }
        public async Task<bool> DeleteAnalyzePatientAsync(int id)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();

            int ? AnalyzesPatientID = await _unitOfWork.SubOrderAnalycesPatients
    .GetAllAsQueryable(true)
    .Where(x => x.SubOrderAnalycePatientID == id).
    Select(x => x.PatientAnaliseID).FirstOrDefaultAsync();
    
            if (AnalyzesPatientID == null)
            {
                await transaction.RollbackAsync();
                return false;
            }


            await _unitOfWork.SubOrderAnalycesPatients.DeleteAsync(id);

            var result = await _unitOfWork.CommitAsync();
            if (result == 0)
            {
                await transaction.RollbackAsync();
                return false;
            }


            await _unitOfWork.AnalycesPatients.DeleteAsync(AnalyzesPatientID.Value);

            result = await _unitOfWork.CommitAsync();

            if (result == 0)
            {
                await transaction.RollbackAsync();
                return false;
            }
            await transaction.CommitAsync();

            return true;
        }
    
    }
}
