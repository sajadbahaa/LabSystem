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
        public async Task<IActionResult> GetAll()
        {
            var patinet = await _patientService.GetAllAsync();
            return Ok(patinet);
        }

        [HttpGet("GetById/{Id}")]
        public async Task<IActionResult> GetById(int Id)
        {
            var patinet = await _patientService.GetByIdAsync(Id);
            if (patinet == null)
                return BadRequest("Patinet Not Found!");

            return Ok(patinet);
        }

        [HttpPost("AddPatient")]
        public async Task<IActionResult> AddNewOne([FromBody] AddPatientDto dto)
        {
            int ? addedPatient = await _patientService.AddOneAsync(dto);
            
            if (addedPatient == null)
                return BadRequest("Patient data is null");

            return Ok(new { PatientID = addedPatient });
        }

        [HttpPut("UpdatePatient/{id}")]
        public async Task<IActionResult> Update([FromBody] UpdatePatientDto dto,int id)
        {

            if (dto == null)
                return BadRequest("Patient data is null");

            bool isUpdated = await _patientService.UpdateAsync(dto,id);

            if (!isUpdated)
                return NotFound("Patient not found");

            return Ok("Patient updated successfully");
        }
        [HttpDelete("DeletePatient/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool isDeleted = await _patientService.DeleteAsync(id);
            if (!isDeleted)
                return NotFound("Patient not found");

            return Ok("Patient deleted successfully");
        }

        [HttpGet("GetCount")]
        public async Task<IActionResult> GetCount()
        {
            int count = await _patientService.GetCountAsync();
            return Ok(new { Count = count });
        }
    }
}
