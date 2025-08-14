using LAB_Buisness.DTOs;
using LAB_Buisness.Exceptions;
using LAB_Buisness.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LAb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SpecilzesController : ControllerBase
    {
        private readonly SpecilzesService _specilzeesService;

        public SpecilzesController(SpecilzesService specilzesService)
        {
            _specilzeesService = specilzesService ;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll(int numpage)
        {
            var specialze = await _specilzeesService.GetAllAsync(numpage);
            return Ok(ApiEnvelope<IEnumerable<SpeciliazeesDtos>>.Ok(specialze,"تم بنجاح",ctx:HttpContext));
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(short id)
        {
            var Specilze = await _specilzeesService.GetByIdAsync(id);
            return Specilze == null ? NotFound(ApiEnvelope<SpeciliazeesDtos>
                .Fail("not Found",404,"Not Found",ctx:HttpContext)) :
                Ok(ApiEnvelope<SpeciliazeesDtos>.Ok(Specilze, "تم بنجاح", ctx: HttpContext));
        }

        [HttpPost("AddOne")]
        public async Task<IActionResult> AddNewOne([FromBody] SpeciliazeesDtos dto)
        {
            short ? addedSpecilze = await _specilzeesService.AddAsync(dto);
            return addedSpecilze == null ?
                BadRequest(ApiEnvelope<short?>.Fail("Failed to add Specilze", 400, "Failed to add Specilze", ctx: HttpContext)) :
                Ok(ApiEnvelope<short?>.Ok(addedSpecilze.Value, "تم الاضافة بنجاح", ctx: HttpContext));
        }

        [HttpPut("Update/{id}")]
        public async Task<IActionResult> Update([FromBody] SpeciliazeesDtos dto, short id)
        {
            bool isUpdated = await _specilzeesService.UpdateAsync(dto, id);

           return !isUpdated ? NotFound(ApiEnvelope<bool>
                .Fail("Specilze not found", 404, "Specilze not found", ctx: HttpContext)) :
                Ok(ApiEnvelope<bool>.Ok(true, "تم التحديث بنجاح", ctx: HttpContext));
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(short id)
        {

            bool isDeleted = await _specilzeesService.DeleteAsync(id);
           return !isDeleted ? NotFound(ApiEnvelope<bool>
                .Fail("Specilze not found", 404, "Specilze not found", ctx: HttpContext)) :
                Ok(ApiEnvelope<bool>.Ok(true, "تم الحذف بنجاح", ctx: HttpContext));
        }
    }
}