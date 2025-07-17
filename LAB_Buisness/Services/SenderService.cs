using AutoMapper;
using LAB_Buisness.DTOs;
using LAB_Buisness.Interfaces;
using LAB_DataAccess.Entities;
using static LAB_Buisness.Exceptions.CustomExceptions;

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

        public async Task<IEnumerable<SenderDto>> GetAllAsync()
        {
            var senders = await _unitOfWork.Senders.GetAllAsync(true);
            return _mapper.Map<IEnumerable<SenderDto>>(senders);
        }
        public async Task<SenderDto?> GetByNameAsync(string name)
        {
            var sender = await _unitOfWork.Senders.FindAsync(s => s.SenderName == name, asNoTracking: true);
            return _mapper.Map<SenderDto?>(sender);
        }
        public async Task<SenderDto?> GetByIdAsync(short id)
        {
            var sender = await _unitOfWork.Senders.GetByIdAsync(id);
            return _mapper.Map<SenderDto?>(sender);
        }
        public async Task<bool> UpdateAsync(SenderDto dto)
        {
            var sender = await _unitOfWork.Senders.GetByIdAsync(dto.SenderID)
                ?? throw new NotFoundException("Sender not found");

            _mapper.Map(dto, sender);
            int result = await _unitOfWork.CommitAsync();
            return result > 0;
        }
        public async Task<bool> DeleteAsync(short id)
        {
            var sender = await _unitOfWork.Senders.GetByIdAsync(id)
                ?? throw new NotFoundException("Sender not found");

            await _unitOfWork.Senders.DeleteAsync(sender.SenderID);
            int result = await _unitOfWork.CommitAsync();
            return result > 0;
        }

        public async Task<int> AddAsync(SenderDto dto)
        {
            var sender = _mapper.Map<Senders>(dto);
            await _unitOfWork.Senders.AddAsync(sender);
            await _unitOfWork.CommitAsync();

            return sender.SenderID;
        }
    }
}
