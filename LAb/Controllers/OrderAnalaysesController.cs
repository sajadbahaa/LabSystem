using LAB_Buisness.DTOs;
using LAB_Buisness.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LAb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderAnalaysesController : ControllerBase
    {
        private readonly OrderAnalycesService _OrderanalyseService;

        public OrderAnalaysesController(OrderAnalycesService OrderanalyseService)
        {
            _OrderanalyseService = OrderanalyseService;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var Orders = await _OrderanalyseService.GetAllAsync();
            return Orders.Count() > 0 ? Ok(Orders) : NotFound("No Orders found");
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var Orderanalyse = await _OrderanalyseService.GetByIdAsync(id);
            if (Orderanalyse == null)
                return BadRequest("OrderAnalayse Not Found!");

            return Ok(Orderanalyse);
        }

        [HttpPost("AddOne")]
        public async Task<IActionResult> AddNewOne([FromBody] OrderAnalyzeDto dto)
        
        {

            int? NewID = await _OrderanalyseService.AddAsync(dto);

            if (NewID == null)
                return BadRequest("Failed to add OrderAnalayse");

            return Ok(new { OrderAnalyseID = NewID.Value });
        }




        //[HttpPut("Update/{id}")]
        //public async Task<IActionResult> Update([FromBody] AnalycesDto dto, int id)
        //{
        //    bool isUpdated = await _analyseService.UpdateAnalzeForAnalyzePatientAsync(dto, id);

        //    if (!isUpdated)
        //        return NotFound("Failled Update Analyse ");

        //    return Ok("Analyse updated successfully");
        //}

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool isDeleted = await _OrderanalyseService.DeleteAsync(id);

            if (!isDeleted)
                return NotFound("OrderAnalayse not found");

            return Ok("OrderAnalayse deleted successfully");
        }
    }
}
