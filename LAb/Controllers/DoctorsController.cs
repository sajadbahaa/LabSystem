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
        private readonly DoctorsService  _doctorsService;

        public DoctorsController(DoctorsService patientService)
        {
            _doctorsService = patientService;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var doctors = await _doctorsService.GetAllAsync();
            return  doctors.Count()>0 ? Ok(doctors) : NotFound("No doctors found");
        }

        [HttpGet("GetById/{Id}")]
        public async Task<IActionResult> GetById(int Id)
        {
            var doctor = await _doctorsService.GetByIdAsync(Id);
            if (doctor == null)
                return BadRequest("Doctor Not Found!");

            return Ok(doctor);
        }

        [HttpPost("AddOne")]
        public async Task<IActionResult> AddNewOne([FromBody] AddDoctorDto dto)
        {
            
            int addedDoctor = await _doctorsService.AddOneAsync(dto);

            if (addedDoctor <= 0)
                return BadRequest("Failed to add doctor");

            return Ok(new { DoctorID = addedDoctor });
        }

        [HttpPut("Update/{id}")]
        public async Task<IActionResult> Update([FromBody] UpdateDoctorDto dto,short id)
        {
            if (dto == null)
                return BadRequest("Doctor data is null");

            bool isUpdated = await _doctorsService.UpdateAsync(dto,id);

            if (!isUpdated)
                return NotFound("Doctor not found");

            return Ok("Doctor updated successfully");
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(short id)
        {
            bool isDeleted = await _doctorsService.DeleteAsync(id);

            if (!isDeleted)
                return NotFound("Doctor not found");

            return Ok("Doctor deleted successfully");
        }
    }
}
