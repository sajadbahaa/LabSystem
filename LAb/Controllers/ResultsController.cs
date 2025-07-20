using LAB_Buisness.DTOs;
using LAB_Buisness.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LAb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResultsController : ControllerBase
    {
        private readonly ResultsService _resultService;

        public ResultsController(ResultsService resultService)
        {
            _resultService = resultService;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var results = await _resultService.GetAllAsync();
            return Ok(results);
        }

        [HttpGet("GetById/{Id}")]
        public async Task<IActionResult> GetById(int Id)
        {
            var results = await _resultService.GetByIdAsync(Id);
            if (results == null)
                return BadRequest("results Not Found!");

            return Ok(results);
        }

        [HttpPost("AddOne")]
        public async Task<IActionResult> AddNewOne([FromBody] ResultsDto dto)
        {

            int NewID = await _resultService.AddAsync(dto);

            if (NewID <= 0)
                return BadRequest("Failed to add result");

            return Ok(new { ResultID = NewID });
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromBody] ResultsDto dto)
        {
            bool isUpdated = await _resultService.UpdateAsync(dto);

            return isUpdated ? Ok("Result updated successfully") : NotFound("result not found");
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(short id)
        {
            bool isDeleted = await _resultService.DeleteAsync(id);

            return isDeleted ? Ok("result deleted successfully") : BadRequest("Result Is Not Deleted");
        }

        [HttpPost("AddRange")]
        public async Task<IActionResult> AddRange([FromBody] List<ResultsDto> results)
        {
            var addResult = await _resultService.AddRangeAsync(results);

            return Ok(addResult);
        }
    }
}
