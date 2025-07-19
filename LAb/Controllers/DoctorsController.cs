using LAB_Buisness.DTOs;
using LAB_Buisness.Services;
using LAB_DataAccess.Entities;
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
            return doctors.Count()>0? Ok(doctors):BadRequest("Not Found");
        }

        [HttpGet("GetById/{Id}")]
        public async Task<IActionResult> GetById(int Id)
        {
            var doctor = await _doctorsService.GetByIdAsync(Id);
            return doctor!=null ? Ok(doctor) : BadRequest("Not Found");
        }

        [HttpPost("AddOne")]
        public async Task<IActionResult> AddNewOne([FromBody] AddDoctorsDto dto)
        {
            if (dto == null) return BadRequest("Failled Adding");

            int addedDoctor = await _doctorsService.AddOneAsync(dto);
            return addedDoctor==0?BadRequest("Failled Adding"):  Ok(new { DoctorID = addedDoctor });
        }

        [HttpPut("Update/{id}")]
        public async Task<IActionResult> Update([FromBody] UpdateDoctorsDto dto,short id)
        {
            bool isUpdated = await _doctorsService.UpdateAsync(dto,id);

            return isUpdated? Ok("Doctor updated successfully"):BadRequest("Failled Update");
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(short id)
        {
            bool isDeleted = await _doctorsService.DeleteAsync(id);

            return isDeleted? Ok("Doctor deleted successfully"):BadRequest("Failled Delete");
        }
    }
}
