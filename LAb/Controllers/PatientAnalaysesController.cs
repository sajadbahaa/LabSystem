using LAB_Buisness.DTOs;
using LAB_Buisness.Exceptions;
using LAB_Buisness.Services;
using Microsoft.AspNetCore.Mvc;

namespace LAb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientAnalaysesController : ControllerBase
    {
        private readonly AnalycesPatientsService _patientanalyseService;

        public PatientAnalaysesController(AnalycesPatientsService patientanalyseService)
        {
            _patientanalyseService = patientanalyseService;
        }

        [HttpGet("GetAll{numpage}")]
        public async Task<IActionResult> GetAll(short numpage)
        {
            var patientanalyses = await _patientanalyseService.GetAllAsync(numpage);
            return Ok(ApiEnvelope<IEnumerable<AnalzePatientDtos>>
                .Ok(patientanalyses,"تم الجلب بنجاح", ctx: HttpContext));
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var patientana = await _patientanalyseService.GetByIdAsync(id);
            return patientana is not null
                ? Ok(ApiEnvelope<AnalzePatientDtos>.Ok(patientana, "تم الجلب بنجاح", ctx: HttpContext))
                : NotFound(ApiEnvelope<AnalzePatientDtos>.Fail("PatientAnalyse not found", StatusCodes.Status404NotFound, ctx: HttpContext));
        }

        [HttpPost("AddOne")]
        public async Task<IActionResult> AddNewOne([FromBody] AnalzePatientDtos dto, int OrderID)
        {
            int? NewID = await _patientanalyseService.AddSubOrderAnalyzePatientAsync(dto, OrderID);

            return NewID.HasValue
                  ? Ok(ApiEnvelope<int>.Ok(NewID.Value, "تم الاضافة بنجاح", ctx: HttpContext))
                  : BadRequest(ApiEnvelope<int>.Fail("Failed to add new analyze patient", StatusCodes.Status400BadRequest, ctx: HttpContext));
        }

        [HttpPut("Update/{id}")]
        public async Task<IActionResult> Update([FromBody] ReplaceAnalzePatientDtos dto, int id)
        {
            bool isUpdated = await _patientanalyseService.UpdateAnalzeForAnalyzePatientAsync(dto, id);

           return isUpdated
                ? Ok(ApiEnvelope<bool>.Ok(true, "تم التحديث بنجاح", ctx: HttpContext))
                : NotFound(ApiEnvelope<bool>.Fail("PatientAnalyse not found", StatusCodes.Status404NotFound, ctx: HttpContext));
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool isDeleted = await _patientanalyseService.DeleteAnalyzePatientAsync(id);

            return isDeleted
                ? Ok(ApiEnvelope<bool>.Ok(true, "تم الحذف بنجاح", ctx: HttpContext))
                : NotFound(ApiEnvelope<bool>.Fail("PatientAnalyse not found", StatusCodes.Status404NotFound, ctx: HttpContext));
        }
    }
}
