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
//            return results.Count()==0?NotFound("Not Found"): Ok(results);
//        }

//        [HttpGet("GetById/{Id}")]
//        public async Task<IActionResult> GetById(int Id)
//        {
//            var results = await _resultService.GetByIdAsync(Id);
//            if (results == null)
//                return BadRequest("results Not Found!");

//            return Ok(results);
//        }

//        [HttpPost("AddRsultList")]
//        public async Task<IActionResult> AddNewOne([FromBody] OrderResultAnalyzeDtos dto)
//        {

//            bool IsAddedSuccessfully = await _resultService.AddResultListAsync(dto);

//            if (!IsAddedSuccessfully)
//                return BadRequest("Failed to add results");

//            return Ok("Results Analyzes Added Successfully" );
        
//        }
//        [HttpPost("AddResult")]
//        public async Task<IActionResult> AddNewOne([FromBody] OrderResultSingleDtos dto)
//        {

//            int ?ResultID = await _resultService.AddResulAnalyzetAsync(dto);

//            if (ResultID==null)
//                return BadRequest("Failed to add results");

//            return Ok($"Results Analyzes Added Successfully  : {ResultID.Value}");

//        }

//        [HttpPut("Update/{id}")]
//        public async Task<IActionResult> Update([FromBody] ResultsDto dto,int id)
//        {
//            bool isUpdated = await _resultService.UpdateResulAnalyzetBySubOrderResultAsync(dto,id);

//            return isUpdated ? Ok("Result updated successfully") : NotFound("result not found");
//        }

//        [HttpDelete("Delete/{id}")]
//        public async Task<IActionResult> Delete(int id)
//        {
//            bool isDeleted = await _resultService.DeleteResulAnalyzesync(id);

//            return isDeleted ? Ok("result deleted successfully") : BadRequest("Result Is Not Deleted");
//        }

//        //[HttpPost("AddRange")]
//        //public async Task<IActionResult> AddRange([FromBody] List<ResultsDto> results)
//        //{
//        //    var addResult = await _resultService.AddRangeAsync(results);

//        //    return Ok(addResult);

//        //}
//    }
//}