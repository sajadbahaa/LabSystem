using LAB_Buisness.DTOs;
using LAB_Buisness.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace LAb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnalaysesController : ControllerBase
    {
        private readonly AnalycesService _analyseService;

        public AnalaysesController(AnalycesService analyseService)
        {
            _analyseService = analyseService;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll(short numpage)
        {
            var doctors = await _analyseService.GetAllAsync(numpage);
            return Ok(ApiEnvelope<IEnumerable<AnalycesQuery>>
            .Ok(doctors, "تم الجلب بنجاح.", ctx: HttpContext));
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var analyse = await _analyseService.GetByIdAsync(id);
            return analyse is null
                ? NotFound(ApiEnvelope<object>.Fail("Analayse not found.", 404, error: "Not Found", ctx: HttpContext))
                : Ok(ApiEnvelope<AnalycesDto>.Ok(analyse, "تم الجلب بنجاح.", ctx: HttpContext));
        }

        [HttpPost("AddOne")]
        public async Task<IActionResult> AddNewOne([FromBody] AnalycesDto dto)
        {
            int? NewID = await _analyseService.AddAsync(dto);

           return NewID.HasValue
                ? Ok(ApiEnvelope<object>.Ok(new { id = NewID.Value }, "تمت الإضافة بنجاح.", StatusCodes.Status201Created, HttpContext))
                : BadRequest(ApiEnvelope<object>.Fail("Failed to add analyse.", 400, error: "Bad Request", ctx: HttpContext));
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromBody] AnalycesDto dto)
        {
            bool isUpdated = await _analyseService.UpdateAsync(dto);

            return isUpdated
                ? Ok(ApiEnvelope<object>.Ok(null, "تم التعديل بنجاح.", ctx: HttpContext))
                : NotFound(ApiEnvelope<object>.Fail("Analayse not found.", 404, "Not Found", ctx: HttpContext));
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool isDeleted = await _analyseService.DeleteAsync(id);

            return isDeleted
                ? Ok(ApiEnvelope<object>.Ok(null, "تم الحذف بنجاح.", ctx: HttpContext))
                : NotFound(ApiEnvelope<object>.Fail("Analayse not found.", 404, "Not Found", ctx: HttpContext));
        }

        [HttpGet("GetByName/{name}")]
        public async Task<IActionResult> GetByName(string name)
        {
            var analyse = await _analyseService.FindByNameAsync(name);
            return analyse is null
                ? NotFound(ApiEnvelope<object>.Fail("Analayse not found.", 404, error: "Not Found", ctx: HttpContext))
                : Ok(ApiEnvelope<AnalycesDto>.Ok(analyse, "تم الجلب بنجاح.", ctx: HttpContext));
        }

        [HttpGet("GetByCategory/{categoryId}")]
        public async Task<IActionResult> GetByCategoryId(short categoryId)
        {
            var analyses = await _analyseService.GetByCategoryAsync(categoryId);
           return analyses is null
                ? NotFound(ApiEnvelope<object>.Fail("No analyses found for this category.", 404, error: "Not Found", ctx: HttpContext))
                : Ok(ApiEnvelope<IEnumerable<AnalycesDto>>.Ok(analyses, "تم الجلب بنجاح.", ctx: HttpContext));
        }

        [HttpGet("Exist/{name}")]
        public async Task<IActionResult> Exist(string name)
        {
            bool exists = await _analyseService.ExistAsync(name);
            return exists
                ? Ok(ApiEnvelope<object>.Ok(null, "Analayse exists.", ctx: HttpContext))
                : NotFound(ApiEnvelope<object>.Fail("Analayse does not exist.", 404, error: "Not Found", ctx: HttpContext));
        }

        [HttpGet("GetByDeviceId/{deviceId}")]
        public async Task<IActionResult> GetByDeviceId(short deviceId)
        {
            var analyses = await _analyseService.GetByDeviceAsync(deviceId);
           return analyses is null
                ? NotFound(ApiEnvelope<object>.Fail("No analyses found for this device.", 404, error: "Not Found", ctx: HttpContext))
                : Ok(ApiEnvelope<IEnumerable<AnalycesDto>>.Ok(analyses, "تم الجلب بنجاح.", ctx: HttpContext));
        }
    }
}
