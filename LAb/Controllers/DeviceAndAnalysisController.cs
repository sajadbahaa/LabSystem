using LAB_Buisness.DTOs;
using LAB_Buisness.Exceptions;
using LAB_Buisness.Services;
using Microsoft.AspNetCore.Mvc;

namespace LAb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DeviceAndAnalysisController : ControllerBase
    {
        private readonly DeviceAndAnalysisService _deviceAndAnalysisService;
        public DeviceAndAnalysisController(DeviceAndAnalysisService deviceAndAnalysisService)
        {
            _deviceAndAnalysisService = deviceAndAnalysisService;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var relations = await _deviceAndAnalysisService.GetAllAsync();
            return Ok(ApiEnvelope<IEnumerable<DeviceAndAnalysisDto>>
                .Ok(relations, "تم الجلب بنجاح.", ctx: HttpContext));
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(short id)
        {
            var relation = await _deviceAndAnalysisService.GetByIdAsync(id);
            return relation is null
                ? NotFound(ApiEnvelope<object>.Fail("العلاقة غير موجودة.", 404, error: "Not Found", ctx: HttpContext))
            : Ok(ApiEnvelope<DeviceAndAnalysisDto>.Ok(relation, "تم الجلب بنجاح.", ctx: HttpContext));
        }

        [HttpPost("Add")]
        public async Task<IActionResult> Add([FromBody] DeviceAndAnalysisDto dto)
        {
            var createdId = await _deviceAndAnalysisService.AddAsync(dto);

            return createdId == null
                ? BadRequest(ApiEnvelope<object>.Fail("فشل في إضافة العلاقة.", 400, createdId.ToString(), ctx: HttpContext))
            : Ok(ApiEnvelope<object>
                .Ok(new { id = createdId }, "تمت الإضافة بنجاح.", StatusCodes.Status201Created, HttpContext));
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromBody] DeviceAndAnalysisDto dto)
        {
            var isUpdated = await _deviceAndAnalysisService.UpdateAsync(dto);
            return isUpdated
                ? Ok(ApiEnvelope<object>.Ok(null, "تم التعديل بنجاح.", ctx: HttpContext))
            : NotFound(ApiEnvelope<object>.Fail("العلاقة غير موجودة.", 404, "Not Found", ctx: HttpContext));
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(short id)
        {
            var isDeleted = await _deviceAndAnalysisService.DeleteAsync(id);
            return isDeleted
                ? Ok(ApiEnvelope<object>.Ok(null, "تم الحذف بنجاح.", ctx: HttpContext))
            : NotFound(ApiEnvelope<object>.Fail("العلاقة غير موجودة.", 404, "Not Found", ctx: HttpContext));
        }
    }
}
