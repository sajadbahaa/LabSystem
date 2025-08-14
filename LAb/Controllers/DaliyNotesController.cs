using LAB_Buisness.DTOs;
using LAB_Buisness.Exceptions;
using LAB_Buisness.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LAb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DaliyNotesController : ControllerBase
    {
        private readonly DaliyNoteService _daliyNoteService;

        public DaliyNotesController(DaliyNoteService daliyNoteService)
        {
            _daliyNoteService = daliyNoteService;
        }

        [HttpGet("GetAll{numpage}")]
        public async Task<IActionResult> GetAll(short numpage)
        {
            var result = await _daliyNoteService.GetAllAsync(numpage);
           return Ok(ApiEnvelope<IEnumerable<DaliyNoteDto>>.Ok(result, "تم الجلب بنجاح.",ctx: HttpContext));
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _daliyNoteService.GetByIdAsync(id);
            return result == null
                ? NotFound(ApiEnvelope<object>.Fail("العنصر غير موجود.", 404, error: "Not Found", ctx: HttpContext))
                : Ok(ApiEnvelope<DaliyNoteDto>.Ok(result, "تم الجلب بنجاح.", ctx: HttpContext));
        }

        [HttpPost("Add")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Add([FromBody] DaliyNoteDto dto)
        {
            int ?id = await _daliyNoteService.AddOneAsync(dto);
            return id.HasValue
                ? Ok(ApiEnvelope<int>.Ok(id.Value, "تم الإضافة بنجاح.", ctx: HttpContext))
                : BadRequest(ApiEnvelope<object>.Fail("فشل في إضافة الملاحظة اليومية.", 400, error: "Bad Request", ctx: HttpContext));
        }

        [HttpPut("Update")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Update([FromBody] DaliyNoteDto dto)
        {
            bool isUpdated = await _daliyNoteService.UpdateAsync(dto);
            return isUpdated
                ? Ok(ApiEnvelope<object>.Ok(null, "تم التحديث بنجاح.", ctx: HttpContext))
                : BadRequest(ApiEnvelope<object>.Fail("فشل في تحديث الملاحظة اليومية.", 400, error: "Bad Request", ctx: HttpContext));
        }

        [HttpDelete("Delete/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Delete(int id)
        {
            bool isDeleted = await _daliyNoteService.DeleteAsync(id);
           return isDeleted
                ? Ok(ApiEnvelope<object>.Ok(null, "تم الحذف بنجاح.", ctx: HttpContext))
                : BadRequest(ApiEnvelope<object>.Fail("فشل في حذف الملاحظة اليومية.", 400, error: "Bad Request", ctx: HttpContext));
        }
    }
}