using LAB_Buisness.DTOs;
using LAB_Buisness.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LAb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentsController : ControllerBase
    {
        private readonly AppointmentService _appointmentService;
        public AppointmentsController(AppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var appointments = await _appointmentService.GetAllAsync();

            return appointments != null ? Ok(appointments) : BadRequest("appointments not found.");
        }

        [HttpGet("GetById{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var appointment = await _appointmentService.GetByIdAsync(id);
            if (appointment == null)
            {
                return NotFound($"Appointment with ID {id} not found.");
            }
            return Ok(appointment);
        }

        [HttpPost("Add")]
        public async Task<IActionResult> AddAsync([FromBody] AppointmentDto appointmentDto)
        {
            int appointmentId = await _appointmentService.AddAsync(appointmentDto);
            return Ok(new { AppointmentId = appointmentId });
        }

        [HttpPut("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] AppointmentDto appointmentDto)
        {
            bool isUpdated = await _appointmentService.UpdateAsync(appointmentDto);

            return !isUpdated ? BadRequest("Failed to update appointment.") : Ok("Appointment updated successfully.");
        }

        [HttpDelete("Delete{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            bool isDeleted = await _appointmentService.DeleteAsync(id);
            return !isDeleted ? BadRequest("Failed to delete appointment.") : Ok("Appointment deleted successfully.");
        }
    }
}
