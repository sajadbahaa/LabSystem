using LAB_Buisness.DTOs;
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

        [HttpGet("GetAllDoctors")]
        public async Task<IActionResult> GetAll()
        {
            var doctors = await _doctorsService.GetAllAsync();
            return  doctors.Count()>0 ? Ok(doctors) : NotFound("No doctors found");
        }

        [HttpGet("GetDoctorInfoById/{Id}")]
        public async Task<IActionResult> GetById(int Id)
        {
            var doctor = await _doctorsService.GetByIdAsync(Id);
            if (doctor == null)
                return BadRequest("Doctor Not Found!");

            return Ok(doctor);
        }
        [HttpPost("AddDoctor")]
        public async Task<IActionResult> AddNewOne([FromBody] DoctorsDto dto)
        {
            if (dto == null)
                return BadRequest("Doctor data is null");
            var addedDoctor = await _doctorsService.AddOneAsync(dto);
            return Ok(new { DoctorID = addedDoctor });
        }
        [HttpPut("UpdateDoctor")]
        public async Task<IActionResult> Update([FromBody] DoctorsDto dto)
        {
            if (dto == null)
                return BadRequest("Doctor data is null");
            var isUpdated = await _doctorsService.UpdateAsync(dto);
            if (!isUpdated)
                return NotFound("Doctor not found");
            return Ok("Doctor updated successfully");
        }
        [HttpDelete("DeleteDoctor/{id}")]
        public async Task<IActionResult> Delete(short id)
        {
            var isDeleted = await _doctorsService.DeleteAsync(id);
            if (!isDeleted)
                return NotFound("Doctor not found");
            return Ok("Doctor deleted successfully");
        }
    }
}
