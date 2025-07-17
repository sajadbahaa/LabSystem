
//using AutoMapper;
//using LAB_Buisness.DTOs;
//using LAB_Buisness.Interfaces;
//using LAB_DataAccess.Entities;
//using Microsoft.EntityFrameworkCore;

//namespace LAB_Buisness.Services
//{
//    public class DevicesService
//    {
//        private readonly IUnitOfWork _unitOfWork;
//        private readonly IMapper _mapper;

//        public DevicesService(IUnitOfWork unitOfWork, IMapper mapper)
//        {
//            _unitOfWork = unitOfWork;
//            _mapper = mapper;
//        }

//        public async Task<IEnumerable<DevicesDto>> GetAllAsync()
//        {
//            var devices = await _unitOfWork.Devices.GetAllAsync(true);
//            return _mapper.Map<IEnumerable<DevicesDto>>(devices);
//        }

//        public async Task<DevicesDto?> GetByIdAsync(ushort id)
//        {
//            var device = await _unitOfWork.Devices.GetByIdAsync(id);
//            return _mapper.Map<DevicesDto?>(device);
//        }

//        public async Task<int> AddAsync(DevicesDto deviceDto)
//        {
//            var device = _mapper.Map<Devices>(deviceDto);
//            await _unitOfWork.Devices.AddAsync(device);
//            return await _unitOfWork.CommitAsync();

//        }

//        public async Task<bool> UpdateAsync(DevicesDto deviceDto)
//        {
//            var device = await _unitOfWork.Devices.GetByIdAsync(deviceDto.DeviceID);
//            if (device == null)
//            {
//                return false;
//            }
//            _mapper.Map(deviceDto, device);
//            await _unitOfWork.Devices.AddAsync(device);
//            await _unitOfWork.CommitAsync();
//            return true;
//        }

//        public async Task<bool> DeleteAsync(ushort id)
//        {
//            var device = await _unitOfWork.Devices.GetByIdAsync(id);
//            if (device == null)
//            {
//                return false;
//            }
//            await _unitOfWork.Devices.DeleteAsync(device.DeviceID);
//            await _unitOfWork.CommitAsync();
//            return true;
//        }

//        public async Task<bool> ExistsAsync(ushort id)
//        {
//            return await _unitOfWork.Devices.ExistsAsync(id);
//        }

//        public async Task<DevicesDto> GetByNameAsync(string name)
//        {
//            var device = await _unitOfWork.Devices.GetAllAsQueryable(true)
//                .FirstOrDefaultAsync(d => d.DeviceName == name);
//            return _mapper.Map<DevicesDto>(device);
//        }
//    }
//}