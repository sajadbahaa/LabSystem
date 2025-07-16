using LAB_Buisness.DTOs;
using LAB_Buisness.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LAb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DaliyNotesController : ControllerBase
    {
        private readonly DaliyNoteService _daliyNoteService;
        
        public DaliyNotesController(DaliyNoteService daliyNoteService)
        {
            _daliyNoteService = daliyNoteService;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _daliyNoteService.GetAllAsync();

            if (result == null || !result.Any())
            {
                return NotFound("No daily notes found.");
            }

            return Ok(result);
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _daliyNoteService.GetByIdAsync(id);
            if (result == null)
            {
                return NotFound($"Daily note with ID {id} not found.");
            }
            return Ok(result);
        }

        [HttpPost("Add")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Add([FromBody] AddDaliyNoteDto dto)
        {
            int id = await _daliyNoteService.AddOneAsync(dto);
            return Ok(new { DaliyNoteID = id });
        }

        [HttpPut("Update")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Update([FromBody] UpdateDaliyNoteDto dto,int id)
        {
            if (dto == null)
            {
                return BadRequest("Daily note data is null");
            }

            bool isUpdated = await _daliyNoteService.UpdateAsync(dto,id);
            if (!isUpdated)
            {
                return NotFound("Daily note not found");
            }
            return Ok("Daily note updated successfully");
        }

        [HttpDelete("Delete/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Delete(int id)
        {
            bool isDeleted = await _daliyNoteService.DeleteAsync(id);
            if (!isDeleted)
            {
                return NotFound($"Daily note with ID {id} not found.");
            }
            return Ok("Daily note deleted successfully");
        }
    }
}
