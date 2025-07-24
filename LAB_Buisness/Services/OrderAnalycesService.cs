
using AutoMapper;
using AutoMapper.QueryableExtensions;
using LAB_Buisness.DTOs;
using LAB_Buisness.Interfaces;
using LAB_DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using static LAB_Buisness.Exceptions.CustomExceptions;

namespace LAB_Buisness.Services
{
    public class OrderAnalycesService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public OrderAnalycesService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<FindOrderAnalyzeDto>> GetAllAsync()
        {
            return await _unitOfWork.OrdersAnalacyces.GetAllAsQueryable(true)
              .ProjectTo<FindOrderAnalyzeDto>(_mapper.ConfigurationProvider).ToListAsync();
        }

        public async Task<FindOrderAnalyzeDto?> GetByIdAsync(int id)
        {
              return await _unitOfWork.OrdersAnalacyces.GetAllAsQueryable(true)
                .Where(x => x.OrderID == id)
                .ProjectTo<FindOrderAnalyzeDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }

        public async Task<int?> AddAsync( OrderAnalyzeDto dto)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                int? OrderID = null;


                var entity = _mapper.Map<OrdersAnalacyces>(dto);

                await _unitOfWork.OrdersAnalacyces.AddAsync(entity);
                if (await _unitOfWork.CommitAsync() == 0)
                {
                    await transaction.RollbackAsync();
                    return null;
                }
                OrderID =  entity.OrderID;

                if (! await _AddSubOrderAnalyzePatientAsync(dto.AnalayzesPatients, OrderID: OrderID.Value))
                {
                    await transaction.RollbackAsync();
                    return null;
                }

                 await transaction.CommitAsync();

                return OrderID.Value;

            }
            catch
            {
                await transaction.RollbackAsync();
                return null;
            }

        }
        private async Task<List<int>?> _AddAnalyzePatientAsync(List<AnalzePatientDtos> dto)
        {
            try
            {

                var entities = dto.Select(item => _mapper.Map<AnalycesPatients>(item)).ToList();

                await _unitOfWork.AnalycesPatients.AddRangeAsync(entities);


                if (await _unitOfWork.CommitAsync() == 0)
                {
                    return null;
                }

                return entities.Select(x => x.AnylisePatientID).ToList();
            }
            catch
            {
                return null;
            }
        }
        private async Task<bool> _AddSubOrderAnalyzePatientAsync(List<AnalzePatientDtos> dto,int OrderID)
        {
            try
            {
                List<int>? list = await _AddAnalyzePatientAsync(dto);

                if (list == null||list.Count==0) { return false; }

                var SubOrders = list.Select(id => new SubOrderAnalycesPatients {OrderID = OrderID,PatientAnaliseID = id }).ToList();

                await _unitOfWork.SubOrderAnalycesPatients.AddRangeAsync(SubOrders);

                if (await _unitOfWork.CommitAsync() == 0) return false;

                return true;

            }
            catch
            {
                return false;
            }
        
        }







        //public async Task<bool> UpdateAnalzeForAnalyzePatientAsync(AnalycesDto dto,int id)
        //{
        //    var existingAnalyzes = await _unitOfWork.Analyces.GetByIdAsync(id);
        //    if (existingAnalyzes is null)
        //        return false;

        //   _mapper.Map(dto, existingAnalyzes);

        //    var result = await _unitOfWork.CommitAsync();
        //    return result > 0;
        //}

        //private async Task<bool> ExistAsync(string name)
        //{
        //    var exist = await _unitOfWork.Analyces.FindAsync(x => x.AnylysisName == name);
        //    return exist != null;
        //}

        private async Task<byte?> _GetOrderStatusAsync(int id,byte status)
        {
            byte ? StatusValue = await _unitOfWork.OrdersAnalacyces.GetAllAsQueryable(true)
                .Where(x => x.OrderID == id && x.OrderStatus == status).Select(x => x.OrderStatus).
                FirstOrDefaultAsync();

            
            return StatusValue==null?null:StatusValue.Value;
        }

        public async Task<bool> IsOrderStatusPendingAsync(int id, byte status)
        {
            return await _GetOrderStatusAsync(id, status) != null;
        }



        
        public async Task<bool> DeleteAnalysePatients(List<int>IDs)
        {
            var AnalysePatients =   await _unitOfWork.AnalycesPatients.
                GetAllAsQueryable(true)
                .Where(x => IDs.Contains(x.AnylisePatientID)).ToListAsync();
            _unitOfWork.AnalycesPatients.RemoveRange(AnalysePatients);
            return await _unitOfWork.CommitAsync() > 0;
        }


        public async Task<bool> DeleteSubOrders(List<int> SubOrderIDs)
        {
            var obj = await _unitOfWork.SubOrderAnalycesPatients.GetAllAsQueryable(true).
                    Where(x => SubOrderIDs.Contains(x.SubOrderAnalycePatientID))
                    .ToListAsync();
            _unitOfWork.SubOrderAnalycesPatients.RemoveRange(obj);

            return await _unitOfWork.CommitAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                var order = await _unitOfWork.OrdersAnalacyces.GetAllAsQueryable(true)
                    .Include(x => x.SubOrderAnalycesPatients)
                    .ThenInclude(x => x.AnalycesPatients)
                    .FirstOrDefaultAsync(i => i.OrderID == id);

                if (order == null)
                {
                    await transaction.RollbackAsync();
                    return false;
                }
 
                var subOrderIDs = order.SubOrderAnalycesPatients
                               .Select(x => x.SubOrderAnalycePatientID)
                               .ToList();

                var patientAnalyzeIds = order.SubOrderAnalycesPatients
                                      .Select(x => x.PatientAnaliseID)
                                      .ToList();


                if (!await DeleteSubOrders(subOrderIDs))
                {
                    await transaction.RollbackAsync();
                    return false;
                }

                if ( !await DeleteAnalysePatients(patientAnalyzeIds))
                {
                    await transaction.RollbackAsync();
                    return false;
                }

        
                await _unitOfWork.OrdersAnalacyces.DeleteAsync(id);

                
                if (await _unitOfWork.CommitAsync()==0)
                {
                    await transaction.RollbackAsync();
                    return false;
                }
                await transaction.CommitAsync();
               
                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                return false;
            }
        }

    }
}
