using LAB_Buisness.DTOs;
using LAB_Buisness.Exceptions;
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

        [HttpGet("GetAll{pageNumber}")]
        public async Task<IActionResult> GetAll(int pageNumber)
        {
            var Orders = await _OrderanalyseService.GetAllAsync(pageNumber);
            return Ok(ApiEnvelope<IEnumerable<FindOrderAnalyzeDto>>.Ok(Orders,"تم الجلب بنجاح.", ctx: HttpContext));
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var Orderanalyse = await _OrderanalyseService.GetByIdAsync(id);
            return Orderanalyse != null
                ? Ok(ApiEnvelope<FindOrderAnalyzeDto>.Ok(Orderanalyse, "تم الجلب بنجاح."))
                : NotFound(ApiEnvelope<FindOrderAnalyzeDto>
                .Fail("OrderAnalyse not found", StatusCodes.Status404NotFound,"Not Found", ctx: HttpContext));
        }

        [HttpPost("AddOne")]
        public async Task<IActionResult> AddNewOne([FromBody] OrderAnalyzeDto dto)
        {
            int? NewID = await _OrderanalyseService.AddAsync(dto);

            return NewID.HasValue
                ? Ok(ApiEnvelope<int>.Ok(NewID.Value, "تم الاضافة بنجاح."))
                : BadRequest(ApiEnvelope<int>
                .Fail("Failed to add OrderAnalyse", StatusCodes.Status400BadRequest, "Bad Request", ctx: HttpContext));
        }
        [HttpPut("UpdateOne")]
        public async Task<IActionResult> UpdateOrderInfo([FromBody] FindOrderAnalyzeDto dto)
        {
            bool NewID = await _OrderanalyseService.UpdateOrderInfoAsync(dto);

            return NewID
                ? Ok(ApiEnvelope<string>.Ok("تم تحديث الطلب بنجاح."))
                : BadRequest(ApiEnvelope<int>
                .Fail("Failed to add OrderAnalyse", StatusCodes.Status400BadRequest, "Bad Request", ctx: HttpContext));
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {

            bool isDeleted = await _OrderanalyseService.DeleteAsync(id);

           return isDeleted
                ? Ok(ApiEnvelope<bool>.Ok(true, "تم الحذف بنجاح.", ctx: HttpContext))
                : NotFound(ApiEnvelope<bool>.Fail("OrderAnalyse not found", StatusCodes.Status404NotFound, "Not Found", ctx: HttpContext));
        }
    }
}