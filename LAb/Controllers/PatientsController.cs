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
            return Ok(patinet);
        }

        [HttpPost("AddPatient")]
        public async Task<IActionResult> AddNewOne([FromBody] PatientDto dto)
        {
            int? addedPatient = await _patientService.AddOneAsync(dto);

            if (!addedPatient.HasValue)
                return BadRequest("Patient data is null");

            return Ok(new { PatientID = addedPatient });
        }

        [HttpPut("UpdatePatient")]
        public async Task<IActionResult> Update([FromBody] PatientDto dto)
        {

            bool isUpdated = await _patientService.UpdateAsync(dto);
            return Ok("Patient updated successfully");
        }
        [HttpDelete("DeletePatient/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool isDeleted = await _patientService.DeleteAsync(id);
           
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
