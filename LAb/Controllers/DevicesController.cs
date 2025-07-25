using LAB_Buisness.DTOs;
using LAB_Buisness.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LAb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DevicesController : ControllerBase
    {
        private readonly DevicesService _devicesService;

        public DevicesController(DevicesService devicesService)
        {
            _devicesService = devicesService;
        }

        
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetDevices()
        {
            var devices = await _devicesService.GetAllAsync();
            if (devices == null || !devices.Any())
            {
                return NotFound("Device not Found!");
            }
            return Ok(devices);
        }

        [HttpGet("GetById{id}")]
        public async Task<IActionResult> GetDeviceById(ushort id)
        {
            var device = await _devicesService.GetByIdAsync(id);
            if (device == null)
            {
                return NotFound("Device not Found!");
            }
            return Ok(device);
        }

        [HttpPost("Add")]
        public async Task<IActionResult> AddDevice([FromBody] DeviesDto deviceDto)
        {
            int? result = await _devicesService.AddAsync(deviceDto);
            if (result > 0)
            {
                return Ok(new { id = result });
            }
            return BadRequest("Failed to add device.");
        }

        [HttpPut("Update/{id}")]
        public async Task<IActionResult> UpdateDevice([FromBody] DeviesDto deviceDto, short id)
        {
            bool result = await _devicesService.UpdateAsync(deviceDto, id);
            return !result ? NotFound("Failled Updated") : Ok("Device updated successfully.");
        }

        [HttpDelete("Delete{id}")]
        public async Task<IActionResult> DeleteDevice(short id)
        {
            bool result = await _devicesService.DeleteAsync(id);
            return !result ? NotFound("Device not delete.") : Ok("Device deleted successfully.");
        }

        [HttpGet("GetByName{name}")]
        public async Task<IActionResult> GetDeviceByName(string name)
        {
            var device = await _devicesService.GetByNameAsync(name);
            if (device == null)
            {
                return NotFound("Device not Found!");
            }
            return Ok(device);
        }
    }
}