using LAB_Buisness.DTOs;
using LAB_Buisness.Exceptions;
using LAB_Buisness.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LAb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientsController : ControllerBase
    {
        private readonly PatientService _patientService;

        public PatientsController(PatientService patientService)
        {
            _patientService = patientService;
        }

        [HttpGet("GetAll")]
        public async ValueTask<IActionResult> GetAll(byte pageNumber, byte pageView)
        {
            var patinet = await _patientService.GetAllAsync(pageNumber, pageView);

            return Ok(ApiEnvelope<IEnumerable<PatientDto>>.Ok(patinet, "تم بنجاح", ctx: HttpContext));
        }

        [HttpGet("GetById/{Id}")]
        public async Task<IActionResult> GetById(int Id)
        {
            var patinet = await _patientService.GetByIdAsync(Id);
            return patinet != null
                ? Ok(ApiEnvelope<PatientDto>.Ok(patinet, "تم بنجاح", ctx: HttpContext))
                : NotFound(ApiEnvelope<PatientDto>.Fail("Patient not found", 404, "Patient with the given ID does not exist", ctx: HttpContext));
        }

        [HttpPost("AddPatient")]
        public async Task<IActionResult> AddNewOne([FromBody] PatientDto dto)
        {
            int addedPatient = await _patientService.AddOneAsync(dto);

            return addedPatient > 0
                ? Ok(ApiEnvelope<int>.Ok(addedPatient, "تم الاضافة بنجاح", ctx: HttpContext))
                : BadRequest(ApiEnvelope<int>.Fail("لم يتم الاضافة", 400, "Patient could not be added", ctx: HttpContext));
        }

        [HttpPut("Update/Patient")]
        public async Task<IActionResult> Update([FromBody] PatientDto dto)
        {
            bool isUpdated = await _patientService.UpdateAsync(dto);
            return isUpdated
                ? Ok(ApiEnvelope<string>.Ok("تم التحديث بنجاح", ctx: HttpContext))
                : NotFound(ApiEnvelope<string>.Fail("لم يتم التحديث", 404, "Patient not found or could not be updated", ctx: HttpContext));
        }

        [HttpDelete("DeletePatient/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool isDeleted = await _patientService.DeleteAsync(id);
            return isDeleted
                ? Ok(ApiEnvelope<string>.Ok("تم الحذف بنجاح", ctx: HttpContext))
                : NotFound(ApiEnvelope<string>.Fail("لم يتم الحذف", 404, "Patient not found or could not be deleted", ctx: HttpContext));
        }

        [HttpGet("GetCount")]
        public async Task<IActionResult> GetCount()
        {
            int count = await _patientService.GetCountAsync();
            return Ok(ApiEnvelope<int>.Ok(count, "تم بنجاح", ctx: HttpContext));
        }

        [HttpGet("GetAllByName{name}")]
        public async Task<IActionResult> GetAllByName(string name)
        {
            var patients = await _patientService.GetByNameAsync(name);
            return Ok(ApiEnvelope<PatientDto>.Ok(patients, "تم بنجاح", ctx: HttpContext));
        }
    }
}