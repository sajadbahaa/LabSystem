using LAB_Buisness.DTOs;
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
        public async Task<IActionResult> GetAll(byte pageNumber,byte pageView)
        {
            var patinet = await _patientService.GetAllAsync(pageNumber,pageView);

            return patinet==null?NotFound("Not Found"): Ok(patinet);
        }

        [HttpGet("GetById/{Id}")]
        public async Task<IActionResult> GetById(int Id)
        {
            var patinet = await _patientService.GetByIdAsync(Id);
            return patinet == null ? BadRequest("Not Found") : Ok(patinet);
        }

        [HttpPost("AddPatient")]
        public async Task<IActionResult> AddNewOne([FromBody] PatientDto dto)
        {
            int addedPatient = await _patientService.AddOneAsync(dto);

            return addedPatient > 0 ? Ok(new { PatientID = addedPatient }) : BadRequest("Patient data is null");
        }

        [HttpPut("Update/Patient")]
        public async Task<IActionResult> Update([FromBody] PatientDto dto)
        {
            bool isUpdated = await _patientService.UpdateAsync(dto);
            return  isUpdated? Ok("Patient updated successfully"):BadRequest("Faiiled Updated Patient");
        }

        [HttpDelete("DeletePatient/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool isDeleted = await _patientService.DeleteAsync(id);
           
            return isDeleted ?  Ok("Patient deleted successfully") : BadRequest("Failled Delete");
        }

        [HttpGet("GetCount")]
        public async Task<IActionResult> GetCount()
        {
            int count = await _patientService.GetCountAsync();
            return Ok(new { Count = count });
        }
    }
}
