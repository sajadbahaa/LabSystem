using LAB_Buisness.DTOs;
using LAB_Buisness.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LAb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SpecilzesController : ControllerBase
    {
        private readonly SpecilzesService _specilzeesService;

        public SpecilzesController(SpecilzesService specilzesService)
        {
            _specilzeesService = specilzesService ;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var specialze = await _specilzeesService.GetAllAsync();
            return specialze.Count() > 0 ? Ok(specialze) : NotFound("No Categores found");
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(short id)
        {
            var Specilze = await _specilzeesService.GetByIdAsync(id);
            return Specilze == null ? BadRequest("Specilze Not Found!") : Ok(Specilze);
        }

        [HttpPost("AddOne")]
        public async Task<IActionResult> AddNewOne([FromBody] SpeciliazeesDtos dto)
        {
            short ? addedSpecilze = await _specilzeesService.AddAsync(dto);
            return addedSpecilze == null ?  BadRequest("Failled Add Specilze ") :
                Ok(new { SpecilzeID = addedSpecilze });
        }

        [HttpPut("Update/{id}")]
        public async Task<IActionResult> Update([FromBody] SpeciliazeesDtos dto, short id)
        {
            bool isUpdated = await _specilzeesService.UpdateAsync(dto, id);

            return !isUpdated ? NotFound("Failled Update Specilze") :
                Ok("Specilze updated successfully");
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(short id)
        {

            bool isDeleted = await _specilzeesService.DeleteAsync(id);
            return !isDeleted ? NotFound("Specilze not found") :
                Ok("Specilze deleted successfully");
        }
    }
}
