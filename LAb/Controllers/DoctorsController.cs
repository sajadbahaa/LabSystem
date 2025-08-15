using LAB_Buisness.DTOs;
using LAB_Buisness.Exceptions;
using LAB_Buisness.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LAb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorsController : ControllerBase
    {
        private readonly DoctorsService _doctorsService;

        public DoctorsController(DoctorsService patientService)
        {
            _doctorsService = patientService;
        }

        [HttpGet("GetAll{numpage}")]
        public async Task<IActionResult> GetAll(short numpage)
        {
            var doctors = await _doctorsService.GetAllAsync(numpage);
            return Ok(ApiEnvelope<IEnumerable<FindDoctorDto>>.Ok(doctors,"تم الجلب بنجاح.",ctx: HttpContext));
        }

        [HttpGet("GetById/{Id}")]
        public async Task<IActionResult> GetById(int Id)
        {
            var doctor = await _doctorsService.GetByIdAsync(Id);
            return doctor == null
                ? NotFound(ApiEnvelope<object>.Fail("العنصر غير موجود.", 404, error: "Not Found", ctx: HttpContext))
                : Ok(ApiEnvelope<FindDoctorDto>.Ok(doctor, "تم الجلب بنجاح.", ctx: HttpContext));
        }

        [HttpPost("AddOne")]
        public async Task<IActionResult> AddNewOne([FromBody] DoctorsDto dto)
        {
            int addedDoctor = await _doctorsService.AddOneAsync(dto);
            return addedDoctor > 0
                ? Ok(ApiEnvelope<int>.Ok(addedDoctor, "تم الاضافة بنجاح.", ctx: HttpContext))
                : BadRequest(ApiEnvelope<object>.Fail("فشل في الاضافة", 400, error: "Bad Request", ctx: HttpContext));
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromBody] DoctorsDto dto)
        {
            bool isUpdated = await _doctorsService.UpdateAsync(dto);

            return isUpdated
                ? Ok(ApiEnvelope<bool>.Ok(isUpdated, "تم التحديث بنجاح.", ctx: HttpContext))
                : BadRequest(ApiEnvelope<object>.Fail("فشل في التحديث", 400, error: "Bad Request", ctx: HttpContext));
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(short id)
        {
            bool isDeleted = await _doctorsService.DeleteAsync(id);

           return isDeleted
                ? Ok(ApiEnvelope<bool>.Ok(isDeleted, "تم الحذف بنجاح.", ctx: HttpContext))
                : NotFound(ApiEnvelope<object>.Fail("العنصر غير موجود.", 404, error: "Not Found", ctx: HttpContext));
        }
    }
}