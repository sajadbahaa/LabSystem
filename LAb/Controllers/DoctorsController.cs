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

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var doctors = await _doctorsService.GetAllAsync();
            return Ok(doctors);
        }

        [HttpGet("GetById/{Id}")]
        public async Task<IActionResult> GetById(int Id)
        {
            var doctor = await _doctorsService.GetByIdAsync(Id);
            return doctor != null ? Ok(doctor) : NotFound("Doctor not Found!");
        }

        [HttpPost("AddOne")]
        public async Task<IActionResult> AddNewOne([FromBody] DoctorsDto dto)
        {
            int addedDoctor = await _doctorsService.AddOneAsync(dto);
            return Ok(new { DoctorID = addedDoctor });
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromBody] DoctorsDto dto)
        {
            bool isUpdated = await _doctorsService.UpdateAsync(dto);

            return isUpdated ? Ok("Doctor updated successfully") : BadRequest("Failled Update");
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(short id)
        {
            bool isDeleted = await _doctorsService.DeleteAsync(id);

            return isDeleted? Ok("Doctor deleted successfully"):BadRequest("Failled Delete");
        }
    }
}
