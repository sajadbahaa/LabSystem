
using AutoMapper;
using LAB_Buisness.DTOs;
using LAB_Buisness.Interfaces;
using LAB_DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace LAB_Buisness.Services
{
    public class DevicesService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DevicesService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DeviesDtos>> GetAllAsync()
        {
            var devices = await _unitOfWork.Devices.GetAllAsync(true);
            return _mapper.Map<IEnumerable<DeviesDtos>>(devices);
        }

        public async Task<DeviesDtos?> GetByIdAsync(ushort id)
        {
            var device = await _unitOfWork.Devices.GetAllAsQueryable(true)
                .FirstOrDefaultAsync(x => x.DeviceID == id);
            return _mapper.Map<DeviesDtos?>(device);
        }

        public async Task<int?> AddAsync(DeviesDtos deviceDto)
        {
            try
            {
                var device = _mapper.Map<Devices>(deviceDto);
                await _unitOfWork.Devices.AddAsync(device);
                 await _unitOfWork.CommitAsync();
                return device.DeviceID;
            }
            catch
            {
                return null;
            }

        }

        public async Task<bool> UpdateAsync(DeviesDtos deviceDto,short id)
        {
       try
            {
                var device = await _unitOfWork.Devices.GetByIdAsync(id);
                if (device == null)
                {
                    return false;
                }
                _mapper.Map(deviceDto, device);
                await _unitOfWork.Devices.UpdateAsync(device);

                return await _unitOfWork.CommitAsync() > 0;

            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteAsync(short id)
        {
            await _unitOfWork.Devices.DeleteAsync(id);
             
            return await _unitOfWork.CommitAsync()>0;
        }

        //public async Task<bool> ExistsAsync(ushort id)
        //{
        //    return await _unitOfWork.Devices.ExistsAsync(id);
        //}

        public async Task<DeviesDtos> GetByNameAsync(string name)
        {
            var device = await _unitOfWork.Devices.GetAllAsQueryable(true)
                .FirstOrDefaultAsync(d => d.DeviceName == name);
            return _mapper.Map<DeviesDtos>(device);
        }
    }
}