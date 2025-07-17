//using LAB_Buisness.DTOs;
//using LAB_Buisness.Services;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace LAb.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class DevicesController : ControllerBase
//    {
//        private readonly DevicesService _devicesService;

//        public DevicesController(DevicesService devicesService)
//        {
//            _devicesService = devicesService;
//        }

//        [HttpGet("GetAll")]
//        public async Task<IActionResult> GetDevices()
//        {
//            var devices = await _devicesService.GetAllAsync();
//            if (devices == null || !devices.Any())
//            {
//                return NotFound("Device not Found!");
//            }
//            return Ok(devices);
//        }

//        [HttpGet("GetById{id}")]
//        public async Task<IActionResult> GetDeviceById(ushort id)
//        {
//            var device = await _devicesService.GetByIdAsync(id);
//            if (device == null)
//            {
//                return NotFound("Device not Found!");
//            }
//            return Ok(device);
//        }

//        [HttpPost("Add")]
//        public async Task<IActionResult> AddDevice([FromBody] DevicesDto deviceDto)
//        {
//            int result = await _devicesService.AddAsync(deviceDto);
//            if (result > 0)
//            {
//                return Ok(new { id = deviceDto.DeviceID });
//            }
//            return BadRequest("Failed to add device.");
//        }

//        [HttpPut("Update")]
//        public async Task<IActionResult> UpdateDevice([FromBody] DevicesDto deviceDto)
//        {
//            if (deviceDto == null || deviceDto.DeviceID == 0)
//            {
//                return BadRequest("Invalid device data.");
//            }
//            bool result = await _devicesService.UpdateAsync(deviceDto);
//            if (!result)
//            {
//                return NotFound("Device not found.");
//            }
//            return Ok("Device updated successfully.");
//        }

//        [HttpDelete("Delete{id}")]
//        public async Task<IActionResult> DeleteDevice(ushort id)
//        {
//            bool result = await _devicesService.DeleteAsync(id);
//            if (!result)
//            {
//                return NotFound("Device not delete.");
//            }
//            return Ok("Device deleted successfully.");
//        }
//    }
//}
