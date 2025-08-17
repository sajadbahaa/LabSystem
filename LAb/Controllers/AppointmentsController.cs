using LAB_Buisness.DTOs;
using LAB_Buisness.Exceptions;
using LAB_Buisness.Services;
using LAB_DataAccess.Entities;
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

        [HttpGet("GetAll{numpage}")]
        public async Task<IActionResult> GetAll(short numpage)
        {
            var appointments = await _appointmentService.GetAllAsync(numpage);

            return Ok(ApiEnvelope<IEnumerable<FindAppointmentsDto>>
                .Ok(appointments, " تم الجلب بنجاح",ctx: HttpContext));
        }

        [HttpGet("GetById{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var appointment = await _appointmentService.GetByIdAsync(id);
            return appointment is null
                ? NotFound(ApiEnvelope<FindAppointmentsDto>.Fail("Appointment not found.", StatusCodes.Status404NotFound, ctx: HttpContext))
                : Ok(ApiEnvelope<FindAppointmentsDto>.Ok(appointment, "Appointment retrieved successfully.", ctx: HttpContext));
        }

        [HttpPost("Add")]
        public async Task<IActionResult> AddAsync([FromBody] AppointmentDto appointmentDto)
        {
            int appointmentId = await _appointmentService.AddAsync(appointmentDto);
            return appointmentId <= 0
                ? BadRequest(ApiEnvelope<int>.Fail("Failed to add appointment.", StatusCodes.Status400BadRequest, ctx: HttpContext))
                : Ok(ApiEnvelope<int>.Ok( appointmentId, "Appointment added successfully.", ctx: HttpContext));
        }

        [HttpPut("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] AppointmentDto appointmentDto)
        {
            bool isUpdated = await _appointmentService.UpdateAsync(appointmentDto);

            return !isUpdated
                ? BadRequest(ApiEnvelope<bool>.Fail("Failed to update appointment.", StatusCodes.Status400BadRequest, ctx: HttpContext))
                : Ok(ApiEnvelope<bool>.Ok(isUpdated, "Appointment updated successfully.", ctx: HttpContext));
        }

        [HttpDelete("Delete{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            bool isDeleted = await _appointmentService.DeleteAsync(id);
            return !isDeleted
                ? NotFound(ApiEnvelope<bool>.Fail("Appointment not found.", StatusCodes.Status404NotFound, ctx: HttpContext))
                : Ok(ApiEnvelope<bool>.Ok(isDeleted, "Appointment deleted successfully.", ctx: HttpContext));
        }
    }
}
