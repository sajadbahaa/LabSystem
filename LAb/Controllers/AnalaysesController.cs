//using LAB_Buisness.DTOs;
//using LAB_Buisness.Services;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace LAb.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class AnalaysesController : ControllerBase
//    {
//        private readonly AnalycesService _analyseService;

//        public AnalaysesController(AnalycesService analyseService)
//        {
//            _analyseService = analyseService;
//        }

//        [HttpGet("GetAll")]
//        public async Task<IActionResult> GetAll()
//        {
//            var doctors = await _analyseService.GetAllAsync();
//            return  doctors.Count()>0 ? Ok(doctors) : NotFound("No analyses found");
//        }

//        [HttpGet("GetById/{PersonID}")]
//        public async Task<IActionResult> GetById(int PersonID)
//        {
//            var analyse = await _analyseService.GetByIdAsync(PersonID);
//            if (analyse == null)
//                return BadRequest("Analayse Not Found!");

//            return Ok(analyse);
//        }

//        [HttpPost("AddOne")]
//        public async Task<IActionResult> AddNewOne([FromBody] AddAnalycesDto dto)
//        {
            
//            int ? NewID = await _analyseService.AddAsync(dto);

//            if (NewID ==null)
//                return BadRequest("Failed to add Analayse / Aanlyse Name Repeated");

//            return Ok(new { AnalyseID = NewID });
//        }

//        [HttpPut("Update/{id}")]
//        public async Task<IActionResult> Update([FromBody] UpdateAnalycesDto dto,int id)
//        {
//          bool isUpdated = await _analyseService.UpdateAsync(dto,id);

//            if (!isUpdated)
//                return NotFound("Failled Update Analyse ");

//            return Ok("Analyse updated successfully");
//        }

//        [HttpDelete("Delete/{id}")]
//        public async Task<IActionResult> Delete(short id)
//        {
//            bool isDeleted = await _analyseService.DeleteAsync(id);

//            if (!isDeleted)
//                return NotFound("Analayse not found");

//            return Ok("Analayse deleted successfully");
//        }
//    }
//}
