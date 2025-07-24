using LAB_Buisness.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LAb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnalaysesController : ControllerBase
    {
        private readonly AnalycesService _analyseService;

        public AnalaysesController(AnalycesService analyseService)
        {
            _analyseService = analyseService;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var doctors = await _analyseService.GetAllAsync();
            return doctors.Count() > 0 ? Ok(doctors) : NotFound("No analyses found");
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var analyse = await _analyseService.GetByIdAsync(id);
            if (analyse == null)
                return BadRequest("Analayse Not Found!");

            return Ok(analyse);
        }

        [HttpPost("AddOne")]
        public async Task<IActionResult> AddNewOne([FromBody] AnalycesDto dto)
        {
            int? NewID = await _analyseService.AddAsync(dto);

            if (NewID == null)
                return BadRequest("Failed to add Analayse / Aanlyse Name Repeated");

            return Ok(new { AnalyseID = NewID });
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromBody] AnalycesDto dto)
        {
            bool isUpdated = await _analyseService.UpdateAsync(dto);

            if (!isUpdated)
                return NotFound("Failled Update Analyse ");

            return Ok("Analyse updated successfully");
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool isDeleted = await _analyseService.DeleteAsync(id);

            if (!isDeleted)
                return NotFound("Analayse not found");

            return Ok("Analayse deleted successfully");
        }

        [HttpGet("GetByName/{name}")]
        public async Task<IActionResult> GetByName(string name)
        {
            var analyse = await _analyseService.FindByNameAsync(name);
            if (analyse == null)
                return NotFound("Analayse not found");
            return Ok(analyse);
        }

        [HttpGet("GetByCategory/{categoryId}")]
        public async Task<IActionResult> GetByCategoryId(short categoryId)
        {
            var analyses = await _analyseService.GetByCategoryAsync(categoryId);
            if (analyses is null || !analyses.Any())
                return NotFound("No analyses found for this device");
            return Ok(analyses);
        }

        [HttpGet("Exist/{name}")]
        public async Task<IActionResult> Exist(string name)
        {
            bool exists = await _analyseService.ExistAsync(name);
            return Ok(exists);
        }

        [HttpGet("GetByDeviceId/{deviceId}")]
        public async Task<IActionResult> GetByDeviceId(short deviceId)
        {
            var analyses = await _analyseService.GetByDeviceAsync(deviceId);
            if (analyses is null || !analyses.Any())
                return NotFound("No analyses found for this device");
            return Ok(analyses);
        }
    }
}
