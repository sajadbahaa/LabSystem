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

        public async Task<IEnumerable<SendersDto>> GetAllAsync()
        {
            var senders = await _unitOfWork.Senders.GetAllAsync(true);
            return _mapper.Map<IEnumerable<SendersDto>>(senders);
        }
        public async Task<SendersDto?> GetByNameAsync(string name)
        {
            var sender = await _unitOfWork.Senders.FindAsync(s => s.Name == name, asNoTracking: true);
            return _mapper.Map<SendersDto?>(sender);
        }
        public async Task<SendersDto?> GetByIdAsync(short id)
        {
            var sender = await _unitOfWork.Senders.GetByIdAsync(id);
            return _mapper.Map<SendersDto?>(sender);
        }


        public async Task<bool> UpdateAsync(SendersDto dto,short id)
        {
            try
            {
                var sender = await _unitOfWork.Senders.GetByIdAsync(id);

                if (sender == null) return false;

                _mapper.Map(dto,sender);

                await _unitOfWork.Senders.UpdateAsync(sender);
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
                bool  ISsenderIDExist = await _unitOfWork.Senders.ExistsAsync(i=>i.SenderID==id);

                if (!ISsenderIDExist ) return false;

                bool IsSenderIDExistInDoctor = await _unitOfWork.Doctors.ExistsAsync(s => s.SenderID == id);

                if (IsSenderIDExistInDoctor) return false;

                await _unitOfWork.Senders.DeleteAsync(id);
                int result = await _unitOfWork.CommitAsync();
                return result > 0;
            
            }
            catch
            {
                return false;
            }

        }

        public async Task<int? > AddAsync(SendersDto dto)
        {
            try
            {
                var sender = _mapper.Map<Senders>(dto);
                await _unitOfWork.Senders.AddAsync(sender);
                await _unitOfWork.CommitAsync();

                return sender.SenderID;

            }
            catch
            {
                return null;
            }
        }
    }
}
