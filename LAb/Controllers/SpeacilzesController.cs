using LAB_Buisness.DTOs;
using LAB_Buisness.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LAb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SpeacilzesController : ControllerBase
    {
        private readonly SpeciliazeesService _speciliazeesService;

        public SpeacilzesController(SpeciliazeesService speacilzeServiceInstance)
        {
            _speciliazeesService = speacilzeServiceInstance;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var specilzes = await _speciliazeesService.GetAllAsync();
            return specilzes.Count() > 0 ? Ok(specilzes) : NotFound("No Specilzes found");
        }

        [HttpGet("GetById/{Id}")]
        public async Task<IActionResult> GetById(ushort Id)
        {
            var categor = await _speciliazeesService.GetByIdAsync(Id);
            if (categor == null)
                return BadRequest("Specilze Not Found!");

            return Ok(categor);
        }

        [HttpPost("AddOne")]
        public async Task<IActionResult> AddNewOne([FromBody] SpeciliazeesDtos  dto)
        {
            ushort? addSpecialze = await _speciliazeesService.AddAsync(dto);

            if (addSpecialze == null)
                return BadRequest("Failled Add Specilze Because Can not add specilze Twice");

            return Ok(new { specilzeID = addSpecialze });

        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromBody] SpeciliazeesDtos dto)
        {
            bool isUpdated = await _speciliazeesService.UpdateAsync(dto);

            if (!isUpdated)
                return NotFound("Can not repeat update Specilze Already Exist / Id Not Found " );

            return Ok("Specilze updated successfully");

        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(ushort id)
        {

            bool isDeleted = await _speciliazeesService.DeleteAsync(id);

            if (!isDeleted)
                return NotFound("Specilze not found");

            return Ok("Specilze deleted successfully");
        }
    }
}
