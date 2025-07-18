//using LAB_Buisness.DTOs;
//using LAB_Buisness.Services;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace LAb.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class ResultsController : ControllerBase
//    {
//        private readonly ResultsService _resultService;

//        public ResultsController(ResultsService resultService)
//        {
//            _resultService = resultService;
//        }

//        [HttpGet("GetAll")]
//        public async Task<IActionResult> GetAll()
//        {
//            var results = await _resultService.GetAllAsync();
//            return results.Count() > 0 ? Ok(results) : NotFound("No results found");
//        }

//        [HttpGet("GetById/{PersonID}")]
//        public async Task<IActionResult> GetById(int PersonID)
//        {
//            var results = await _resultService.GetByIdAsync(PersonID);
//            if (results == null)
//                return BadRequest("results Not Found!");

//            return Ok(results);
//        }

//        [HttpPost("AddOne")]
//        public async Task<IActionResult> AddNewOne([FromBody] AddResultsDtos dto)
//        {

//            int NewID = await _resultService.AddAsync(dto);

//            if (NewID <= 0)
//                return BadRequest("Failed to add result");

//            return Ok(new { ResultID = NewID });
//        }

//        [HttpPut("Update/{id}")]
//        public async Task<IActionResult> Update([FromBody] UpdateResultsDtos dto,int id)
//        {
//            bool isUpdated = await _resultService.UpdateAsync(dto,id);

//            if (!isUpdated)
//                return NotFound("result not found");

//            return Ok("Result updated successfully");
//        }

//        [HttpDelete("Delete/{id}")]
//        public async Task<IActionResult> Delete(short id)
//        {
//            bool isDeleted = await _resultService.DeleteAsync(id);

//            if (!isDeleted)
//                return NotFound("result not found");

//            return Ok("result deleted successfully");
//        }
//    }
//}
