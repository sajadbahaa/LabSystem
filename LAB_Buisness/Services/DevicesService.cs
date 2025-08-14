
using AutoMapper;
using LAB_Buisness.DTOs;
using LAB_Buisness.Interfaces;
using LAB_DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace LAB_Buisness.Services
{
    public class DevicesService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;

        public async Task<IEnumerable<DeviesDto>> GetAllAsync()
        {
            var devices = await _unitOfWork.Devices.GetAllAsync(true);
            return _mapper.Map<IEnumerable<DeviesDto>>(devices);
        }

        public async Task<DeviesDto?> GetByIdAsync(ushort id)
        {
            var device = await _unitOfWork.Devices.GetAllAsQueryable(true)
                .FirstOrDefaultAsync(x => x.DeviceID == id);
            return _mapper.Map<DeviesDto?>(device);
        }

        public async Task<int?> AddAsync(DeviesDto deviceDto)
        {
            var device = _mapper.Map<Devices>(deviceDto);
            await _unitOfWork.Devices.AddAsync(device);
            await _unitOfWork.CommitAsync();
            return device.DeviceID;
        }

        public async Task<bool> UpdateAsync(DeviesDto deviceDto)
        {

            var device = await _unitOfWork.Devices.GetByIdAsync(deviceDto.DeviceID);
            if (device == null)
            {
                return false;
            }
            _mapper.Map(deviceDto, device);
            await _unitOfWork.Devices.UpdateAsync(device);

            return await _unitOfWork.CommitAsync() > 0;
        }

        public async Task<bool> DeleteAsync(short id)
        {
            if (id <= 0)
                return false;
            await _unitOfWork.Devices.DeleteAsync(id);
            return await _unitOfWork.CommitAsync()>0;
        }

        public async Task<DeviesDto> GetByNameAsync(string name)
        {
            var device = await _unitOfWork.Devices.GetAllAsQueryable(true)
                .FirstOrDefaultAsync(d => d.DeviceName == name);
            return _mapper.Map<DeviesDto>(device);
        }
    }
}