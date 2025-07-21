using LAB_Buisness.DTOs;
using LAB_Buisness.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LAb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnalaysesDeviceRelationsController : ControllerBase
    {
        private readonly AnalyzeDeviceRelationService _analyseDeviceRealtionService;

        public AnalaysesDeviceRelationsController(AnalyzeDeviceRelationService analyseDeviceRealtionService)
        {
            _analyseDeviceRealtionService = analyseDeviceRealtionService;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var entities = await _analyseDeviceRealtionService.GetAllAsync();
            return entities.Count() > 0 ? Ok(entities) : NotFound("No  found");
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(short id)
        {
            var entity = await _analyseDeviceRealtionService.GetByIdAsync(id);
            if (entity == null)
                return BadRequest("Not Found!");

            return Ok(entity);
        }

        [HttpPost("AddOne")]
        public async Task<IActionResult> AddNewOne([FromBody] AddAnalyzeDeviceRelationDtos dto)
        
        {

            int? NewID = await _analyseDeviceRealtionService.AddAsync(dto);

            if (NewID == null)
                return BadRequest("Failed to adding");
            return Ok(new { ID = NewID });
        }

        [HttpPut("Update/Relatoion/Analyze/{id}")]
        public async Task<IActionResult> Update([FromBody] UpdateAnalyzeRelationDtos dto, short id)
        {
            bool isUpdated = await _analyseDeviceRealtionService.UpdateAsync(dto, id);

            if (!isUpdated)
                return NotFound("Failled Update Analyse ");

            return Ok("Analyse updated successfully");
        }

        [HttpPut("Update/Relatoion/Replace/Device/{id}")]
        public async Task<IActionResult> Update([FromBody] ReplaceDeviceIDRelationDtos dto, short id)
        {
            bool isUpdated = await _analyseDeviceRealtionService.UpdateAsync(dto, id);

            if (!isUpdated)
                return NotFound("Failled Replace Device ");

            return Ok("Replacing Device successfully");
        }


        [HttpPut("Update/Relatoion/Device/{id}")]
        public async Task<IActionResult> Update([FromBody] UpdateDeviceInfoRelationDtos dto, short id)
        {
            bool isUpdated = await _analyseDeviceRealtionService.UpdateAsync(dto, id);

            if (!isUpdated)
                return NotFound("Failled Update Device ");

            return Ok("Device updated successfully");
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(short id)
        {
            bool isDeleted = await _analyseDeviceRealtionService.DeleteAsync(id);

            if (!isDeleted)
                return NotFound("Relatino not found");

            return Ok("Relation deleted successfully");
        }


        [HttpPost("Exist/AnalzeAndDevie")]
        public async Task<IActionResult> Exist(AddAnalyzeDeviceRelationDtos dto)
        {
            bool isExist = await _analyseDeviceRealtionService.ExistAnalzeAndDevieAsync(dto);

            if (!isExist)
                return NotFound("Relatino not found");

            return Ok("Relation Found");
        }
    }
}
