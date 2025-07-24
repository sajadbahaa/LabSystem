using AutoMapper;
using LAB_Buisness.DTOs;
using LAB_Buisness.Interfaces;
using LAB_DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using System.Runtime.InteropServices;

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


        private async Task<int?> _AddResultAndReturnIDAsync(ResultsDto dto)
        {


            var entity = _mapper.Map<Results>(dto);

            await _unitOfWork.Results.AddAsync(entity);
            ;

            return await _unitOfWork.CommitAsync()==0?null: entity.ResultID;
        }


        public async Task<int?> AddResulAnalyzetAsync(OrderResultSingleDtos dto)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();

            
            int? ResultID = await _AddResultAndReturnIDAsync(dto.Result);
            if (ResultID==null)
            {
                await transaction.RollbackAsync();
                return null;
            }

            var entity = new SubOrdesrAnalycesResults { ResultAnalyceID = ResultID.Value, SubOrderAnalycePatientID = dto.SubOrderID };
            await _unitOfWork.SubOrdesrAnalycesResults.AddAsync(entity);
            ;

            if (await _unitOfWork.CommitAsync() == 0)
            {
                await transaction.RollbackAsync();
                return null;
            }
            await transaction.CommitAsync();
            return ResultID.Value;
        }

        private async Task<List<int>?> _AddListResultsAndReturnIDsAsync(List<ResultsDto> dto)
        {
            var entities = dto.Select(item => _mapper.Map<Results>(item)).ToList();

            await _unitOfWork.Results.AddRangeAsync(entities);
            return await _unitOfWork.CommitAsync() == 0 ? null : entities.Select(x => x.ResultID).ToList();
        }

        private async Task<List<int>?> _GetAllSubOrderByOrderIDAsync(int OrderID)
        {
            var res =

               await _unitOfWork.OrdersAnalacyces
                       .GetAllAsQueryable(true)
                       .Where(x => x.OrderID == OrderID)
                       .SelectMany(x => x.SubOrderAnalycesPatients
                       .Select(y => y.SubOrderAnalycePatientID)
                       ).ToListAsync();
            return res == null ? null : res;
        }


        private async Task<bool> _CreateSubOrderResultsAsync(OrderResultAnalyzeDtos dto)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();

            var listSubOrdersIDs = await _GetAllSubOrderByOrderIDAsync(dto.OrderID);

            if (listSubOrdersIDs == null)
            {
                await transaction.RollbackAsync();
                return false;

            }

            var listResultIDs = await _AddListResultsAndReturnIDsAsync(dto.ResultAnalyzes);
            if (listResultIDs == null)
            {
                await transaction.RollbackAsync();
                return false;
            }

            var entities = new List<SubOrdesrAnalycesResults>();
            for (int i = 0; i < listSubOrdersIDs.Count; i++)
            {
                entities.Add(new SubOrdesrAnalycesResults
                {
                    SubOrderAnalycePatientID = listSubOrdersIDs[i],
                    ResultAnalyceID = listResultIDs[i]
                });


            }
            await _unitOfWork.SubOrdesrAnalycesResults.AddRangeAsync
                   (entities);
            if (await _unitOfWork.CommitAsync() == 0)
            {
                await transaction.RollbackAsync();
                return false;
            }

            await transaction.CommitAsync();
            return true;

        }
        public async Task<bool> AddResultListAsync(OrderResultAnalyzeDtos dto)
        {
            return await _CreateSubOrderResultsAsync(dto);
        }

        

        public async Task<bool> UpdateResulAnalyzetBySubOrderResultAsync(ResultsDto dto,int SubOrderResultID)
        {
            var entity =
                 await _unitOfWork.SubOrdesrAnalycesResults
                 .GetAllAsQueryable(true)
                 .Include(x => x.ResultAnalyces)
                 .FirstOrDefaultAsync(x => x.ID == SubOrderResultID)
                 ;

            if (entity == null) return false;

            _mapper.Map(dto, entity.ResultAnalyces);

            await _unitOfWork.Results.UpdateAsync(entity.ResultAnalyces);

            return await _unitOfWork.CommitAsync()==0?false:true;
        }

        public async Task<bool> DeleteResulAnalyzesync(int SubOrderResultID)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            int? resultID =
                 await _unitOfWork.SubOrdesrAnalycesResults
                 .GetAllAsQueryable(true).
                 Where(x => x.ID == SubOrderResultID)
                 .Select(x => x.ResultAnalyceID)
                 .FirstOrDefaultAsync();
                 ;
            if (resultID == null)
            {
                await transaction.RollbackAsync();
                return false;
            }
            
            await _unitOfWork.SubOrdesrAnalycesResults
                .DeleteAsync(SubOrderResultID);

            var res = await _unitOfWork.CommitAsync();
            if (res==0)
            {
                await transaction.RollbackAsync();
                return false;
            }

            await _unitOfWork.Results
                .DeleteAsync(resultID.Value);

            res = await _unitOfWork.CommitAsync();

            if (res == 0)
            {
                await transaction.RollbackAsync();
                return false;
            }
            await transaction.CommitAsync();
            return true;
        
        }




        //public async Task<bool> UpdateAsync(ResultsDto dto)
        //{
        //    var existingEntity = await _unitOfWork.Results.GetByIdAsync(dto.ResultID);
        //    if (existingEntity == null)
        //        return false;

        //    _mapper.Map(dto, existingEntity);

        //    await _unitOfWork.Results.UpdateAsync(existingEntity);
        //    await _unitOfWork.CommitAsync();

        //    return true;
        //}

        //public async Task<bool> DeleteAsync(int id)
        //{
        //    if (id <= 0)
        //        return false;

        //    var existingResult = await _unitOfWork.Results.GetByIdAsync(id);
        //    if (existingResult == null)
        //        return false;


        //    await _unitOfWork.Results.DeleteAsync(id);
        //    await _unitOfWork.CommitAsync();

        //    return true;
        //}

        public async Task<List<int>> AddRangeAsync(List<ResultsDto> dtos)
        {
            var entities = _mapper.Map<List<Results>>(dtos);
            await _unitOfWork.Results.AddRangeAsync(entities);
            await _unitOfWork.CommitAsync();
            return [.. entities.Select(e => e.ResultID)];
        }

    }
}
