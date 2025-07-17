using AutoMapper;
using AutoMapper.QueryableExtensions;
using LAB_Buisness.DTOs;
using LAB_Buisness.Interfaces;
using LAB_DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using static LAB_Buisness.Exceptions.CustomExceptions;

namespace LAB_Buisness.Services
{
    public class DoctorsService
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DoctorsService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DoctorsDto>> GetAllAsync()
        {
            return await _unitOfWork.Doctors.GetAllAsQueryable()
                .ProjectTo<DoctorsDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<DoctorsDto?> GetByIdAsync(int Id)
        {
            return await _unitOfWork.Doctors.GetAllAsQueryable(true).Where(x => x.DoctorID == Id)
                                .ProjectTo<DoctorsDto>(_mapper.ConfigurationProvider)
                                .FirstOrDefaultAsync();
        }

        public async Task<short> AddOneAsync(DoctorsDto dto)
        {

            //await using var tx = await _unitOfWork.BeginTransactionAsync();
            //try
            //{
            //    var senderId = await GetOrCreateSenderIdAsync(dto.SenderName);

            //    var doctor = _mapper.Map<Doctors>(dto);
            //    doctor.SenderID = senderId;

            //    await _unitOfWork.Doctors.AddAsync(doctor);
            //    await _unitOfWork.CommitAsync();

            //    await tx.CommitAsync();
            //    return doctor.DoctorID;
            //}
            //catch
            //{
            //    await tx.RollbackAsync();
            //    throw;
            //}
            //bool IsNameRepeated = await ExistAsync(dto.Name!);
            //if (IsNameRepeated) throw new BadRequestException("الاسم موجود مسبقا");

            var de = _mapper.Map<Doctors>(dto);
            await _unitOfWork.Doctors.AddAsync(de);
            await _unitOfWork.CommitAsync();
            return de.DoctorID;
        }

        public async Task<DoctorsDto?> GetByNameAsync(string name)
        {
            return await _unitOfWork.Doctors.GetAllAsQueryable()
                .Where(d => d.Name == name)
                .ProjectTo<DoctorsDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }

        public async Task<bool> UpdateAsync(DoctorsDto dto)
        {
            await using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                var existingDoctor = await _unitOfWork.Doctors.GetByIdAsync(dto.DoctorID)
                    ?? throw new NotFoundException("الطبيب غير موجود");

                short? senderId = null;

                if (!string.IsNullOrWhiteSpace(dto.SenderName))
                {
                    senderId = await _unitOfWork.Senders
                        .GetAllAsQueryable()
                        .Where(s => s.SenderName == dto.SenderName)
                        .Select(s => (short?)s.SenderID)
                        .FirstOrDefaultAsync();

                    if (senderId == null)
                    {
                        var  newsender = _mapper.Map<Senders>(dto);
                        await _unitOfWork.Senders.AddAsync(newsender);
                        await _unitOfWork.CommitAsync(); 
                        senderId = newsender.SenderID;
                    }
                }

                _mapper.Map(dto, existingDoctor);
                existingDoctor.SenderID = senderId;

                await _unitOfWork.Doctors.UpdateAsync(existingDoctor);
                await _unitOfWork.CommitAsync();

                await transaction.CommitAsync();
                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        public  async Task<short?> GetOrCreateSenderIdAsync( string? senderName)
        {
            if (string.IsNullOrWhiteSpace(senderName))
                return null;

            var existingId = await _unitOfWork.Senders.GetAllAsQueryable()
                .Where(s => s.SenderName == senderName)
                .Select(s => (short?)s.SenderID)
                .FirstOrDefaultAsync();

            if (existingId != null)
                return existingId;

            var newSender = new Senders { SenderName = senderName };
            await _unitOfWork.Senders.AddAsync(newSender);
            await _unitOfWork.CommitAsync();
            return newSender.SenderID;
        }
        public async Task<bool> DeleteAsync(short id)
        {
            var doctor = await _unitOfWork.Doctors.GetByIdAsync(id);

            if (doctor == null)
                throw new NotFoundException("الطبيب غير موجود");

            await _unitOfWork.Doctors.DeleteAsync(doctor.DoctorID);
            return  await _unitOfWork.CommitAsync() > 0;
        }
    }
}