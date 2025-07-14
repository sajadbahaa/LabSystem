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

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var appointments = await _appointmentService.GetAllAsync();
            if (appointments == null || !appointments.Any())
            {
                return NotFound("No appointments found.");
            }
            return Ok(appointments);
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
        public async Task<IActionResult> Add([FromBody] AppointmentDto appointmentDto)
        {
            var result = await _appointmentService.AddAsync(appointmentDto);
            if (result > 0)
            {
                return Ok(new { AppointmentId = result });
            }
            return BadRequest("Failed to add appointment.");
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromBody] AppointmentDto appointmentDto)
        {
            if (appointmentDto == null || appointmentDto.AppoitmentID <= 0)
            {
                return BadRequest("Invalid appointment data.");
            }

            bool result = await _appointmentService.UpdateAsync(appointmentDto);

            if (result)
            {
                return Ok("Appointment updated successfully.");
            }
            return NotFound($"Appointment with ID {appointmentDto.AppoitmentID} not found.");
        }

        [HttpDelete("Delete{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool result = await _appointmentService.DeleteAsync(id);
            if (result)
            {
                return Ok("Appointment deleted successfully.");
            }
            return NotFound($"Appointment with ID {id} not found.");
        }
    }
}
