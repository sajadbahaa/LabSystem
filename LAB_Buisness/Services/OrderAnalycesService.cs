
using AutoMapper;
using AutoMapper.QueryableExtensions;
using LAB_Buisness.DTOs;
using LAB_Buisness.Interfaces;
using LAB_DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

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

        public async Task<IEnumerable<FindOrderAnalyzeDto>> GetAllAsync(int pageNumber = 1)
        {
            const int pageSize = 20;

            return await _unitOfWork.OrdersAnalacyces
                .GetAllAsQueryable(true).Include(x => x.Senders)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ProjectTo<FindOrderAnalyzeDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<FindOrderAnalyzeDto?> GetByIdAsync(int id)
        {
            return await _unitOfWork.OrdersAnalacyces.GetAllAsQueryable(true)
              .Where(x => x.OrderID == id)
              .ProjectTo<FindOrderAnalyzeDto>(_mapper.ConfigurationProvider)
              .FirstOrDefaultAsync();
        }

        public async Task<int?> AddAsync(OrderAnalyzeDto dto)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                int ?senderID =null ;
                if (!string.IsNullOrEmpty(dto.SenderName))
                {
                    var sender = await _unitOfWork.Senders.GetAllAsQueryable(false).Where(x => x.SenderName == dto.SenderName).FirstOrDefaultAsync();
                    if (sender != null)
                        senderID = sender.SenderID;

                }
                int? OrderID = null;
                var entity = _mapper.Map<Orders>(dto);
                entity.SenderID  = senderID.HasValue?senderID.Value:null ;
                await _unitOfWork.OrdersAnalacyces.AddAsync(entity);
                if (await _unitOfWork.CommitAsync() == 0)
                {
                    await transaction.RollbackAsync();
                    return null;
                }
                OrderID = entity.OrderID;

                if (!await _AddSubOrderAnalyzePatientAsync(dto.AnalayzesPatients, OrderID: OrderID.Value))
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
        public async Task<bool> UpdateOrderInfoAsync(FindOrderAnalyzeDto dto)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();

            int? senderID = null;
            if (!string.IsNullOrEmpty(dto.SenderName))
            {
                var sender = await _unitOfWork.Senders.GetAllAsQueryable(false).Where(x => x.SenderName == dto.SenderName).FirstOrDefaultAsync();
                if (sender != null)
                    senderID = sender.SenderID;
                else 
                {
                    sender = _mapper.Map<Senders>(dto);
                    await _unitOfWork.Senders.AddAsync(sender);
                    if (await _unitOfWork.CommitAsync()>0)
                    {
                        senderID = sender.SenderID;
                    }

                }
            }
            var entity = _mapper.Map<Orders>(dto);
            entity.SenderID = senderID.HasValue ? senderID.Value : null;
            await _unitOfWork.OrdersAnalacyces.UpdateAsync(entity);
            
            if (await _unitOfWork.CommitAsync() == 0)
            {
                await transaction.RollbackAsync();
                return false;
            }
            await transaction.CommitAsync();
            return true;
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

        private async Task<bool> _AddSubOrderAnalyzePatientAsync(List<AnalzePatientDtos> dto, int OrderID)
        {
            List<int>? list = await _AddAnalyzePatientAsync(dto);

            if (list == null || list.Count == 0) { return false; }

            var SubOrders = list.Select(id => new SubOrderAnalycesPatients
            { OrderID = OrderID, PatientAnaliseID = id }).ToList();

            await _unitOfWork.SubOrderAnalycesPatients.AddRangeAsync(SubOrders);

            return await _unitOfWork.CommitAsync() != 0;

        }

        public async Task<bool> DeleteAnalysePatients(List<int> IDs)
        {
            var AnalysePatients = await _unitOfWork.AnalycesPatients.
                GetAllAsQueryable(true)
                .Where(x => IDs.Contains(x.AnylisePatientID)).ToListAsync();
            await _unitOfWork.AnalycesPatients.RemoveRange(AnalysePatients);
            return await _unitOfWork.CommitAsync() > 0;
        }

        public async Task<bool> DeleteSubOrders(List<int> SubOrderIDs)
        {
            var obj = await _unitOfWork.SubOrderAnalycesPatients.GetAllAsQueryable(true).
                    Where(x => SubOrderIDs.Contains(x.SubOrderAnalycePatientID))
                    .ToListAsync();
            await _unitOfWork.SubOrderAnalycesPatients.RemoveRange(obj);

            return await _unitOfWork.CommitAsync() > 0;
        }

        public async ValueTask<bool> DeleteAsync(int id)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
#pragma warning disable CS8620 // Argument cannot be used for parameter due to differences in the nullability of reference types.
                var order = await _unitOfWork.OrdersAnalacyces.GetAllAsQueryable(true)
               .Include(x => x.SubOrderAnalycesPatients)
               .ThenInclude(x => x.AnalycesPatients)
               .FirstOrDefaultAsync(i => i.OrderID == id);
#pragma warning restore CS8620 // Argument cannot be used for parameter due to differences in the nullability of reference types.

                if (order != null && order.OrderStatus == 1)
                {

                    var subOrderIDs = order.SubOrderAnalycesPatients!
                                   .Select(x => x.SubOrderAnalycePatientID)
                                   .ToList();

                    var patientAnalyzeIds = order.SubOrderAnalycesPatients!
                                          .Select(x => x.PatientAnaliseID)
                                          .ToList();

                    if (!await DeleteSubOrders(subOrderIDs))
                    {
                        await transaction.RollbackAsync();
                        return false;
                    }

                    if (!await DeleteAnalysePatients(patientAnalyzeIds))
                    {
                        await transaction.RollbackAsync();
                        return false;
                    }

                    await _unitOfWork.OrdersAnalacyces.DeleteAsync(id);


                    if (await _unitOfWork.CommitAsync() == 0)
                    {
                        await transaction.RollbackAsync();
                        return false;
                    }
                    await transaction.CommitAsync();

                    return true;
                }
                else
                {
                    await transaction.RollbackAsync();
                    return false;
                }


            }
            catch
            {
                await transaction.RollbackAsync();
                return false;
            }
        }
    }
}