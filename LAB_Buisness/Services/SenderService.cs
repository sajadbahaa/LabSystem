using AutoMapper;
using AutoMapper.QueryableExtensions;
using LAB_Buisness.DTOs;
using LAB_Buisness.Interfaces;
using LAB_DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace LAB_Buisness.Services
{
    public class SenderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SenderService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SendersDto>> GetAllAsync(int NumPage = 1)
        {
            return await _unitOfWork.Senders.GetAllAsQueryable(asNoTracking: true)
                .Skip((NumPage - 1) * 20)
                .Take(20)
                .ProjectTo<SendersDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }
        public async Task<SendersDto?> GetByNameAsync(string name)
        {
            var sender = await _unitOfWork.Senders.FindAsync(s => s.SenderName == name, asNoTracking: true);
            return _mapper.Map<SendersDto?>(sender);
        }
        public async Task<SendersDto?> GetByIdAsync(short id)
        {
            var sender = await _unitOfWork.Senders.GetByIdAsync(id);
            return _mapper.Map<SendersDto?>(sender);
        }

        public async Task<bool> UpdateAsync(SendersDto dto)
        {
            var sender = await _unitOfWork.Senders.GetByIdAsync(dto.SenderID);

            if (sender == null) return false;

            _mapper.Map(dto, sender);

            return await _unitOfWork.CommitAsync() > 0;
        }

        public async Task<bool> DeleteAsync(short id)
        {
            bool ISsenderIDExist = await _unitOfWork.Senders.ExistsAsync(i => i.SenderID == id);

            if (!ISsenderIDExist) return false;

            await _unitOfWork.Senders.DeleteAsync(id);
            int result = await _unitOfWork.CommitAsync();
            return result > 0;
        }

        public async Task<int?> AddAsync(SendersDto dto)
        {
            var sender = _mapper.Map<Senders>(dto);
            await _unitOfWork.Senders.AddAsync(sender);
            await _unitOfWork.CommitAsync();

            return sender.SenderID;
        }
    }
}
