using LAB_Buisness.DTOs;
using LAB_Buisness.Exceptions;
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
            var items = await _devicesService.GetAllAsync();
            return Ok(ApiEnvelope<IEnumerable<DeviesDto>>.Ok(items, "تم الجلب بنجاح.", ctx: HttpContext));
        }

        [HttpGet("GetById{id}")]
        public async Task<IActionResult> GetDeviceById(ushort id)
        {
            var item = await _devicesService.GetByIdAsync(id);
            if (item is null)
                return NotFound(ApiEnvelope<object>.Fail("العنصر غير موجود.", 404, error: "Not Found", ctx: HttpContext));

            return Ok(ApiEnvelope<DeviesDto>.Ok(item, "تم الجلب بنجاح.", ctx: HttpContext));
        }

        [HttpPost("Add")]
        public async Task<IActionResult> AddDevice([FromBody] DeviesDto deviceDto)
        {
            int? id = await _devicesService.AddAsync(deviceDto);
            var data = new { id };
            return StatusCode(StatusCodes.Status201Created,
                ApiEnvelope<object>.Ok(data, "تمت الإضافة بنجاح.", StatusCodes.Status201Created, HttpContext));
        }

        [HttpPut("Update")]
        public async Task<IActionResult> UpdateDevice([FromBody] DeviesDto deviceDto)
        {
            bool ok = await _devicesService.UpdateAsync(deviceDto);
            if (!ok)
                return NotFound(ApiEnvelope<object>.Fail("العنصر غير موجود.", 404, "Not Found", ctx: HttpContext));

            return Ok(ApiEnvelope<object>.Ok(null, "تم التعديل بنجاح.", ctx: HttpContext));
        }

        [HttpDelete("Delete{id}")]
        public async Task<IActionResult> DeleteDevice(short id)
        {
            bool result = await _devicesService.DeleteAsync(id);
            if (!result)
                return Conflict(ApiEnvelope<object>.Fail("لا يمكن الحذف لوجود سجلات مرتبطة.", 409, "HasReferences", ctx: HttpContext));

            return Ok(ApiEnvelope<object>.Ok(null, "تم الحذف بنجاح.", ctx: HttpContext));
        }

        [HttpGet("GetByName{name}")]
        public async Task<IActionResult> GetDeviceByName(string name)
        {
            var item = await _devicesService.GetByNameAsync(name);
            if (item is null)
                return NotFound(ApiEnvelope<object>.Fail("العنصر غير موجود.", 404, error: "Not Found", ctx: HttpContext));

            return Ok(ApiEnvelope<DeviesDto>.Ok(item, "تم الجلب بنجاح.", ctx: HttpContext));
        }
    }
}