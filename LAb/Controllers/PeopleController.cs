using LAB_Buisness.DTOs;
using LAB_Buisness.Exceptions;
using LAB_Buisness.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LAb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PeopleController : ControllerBase
    {
        private readonly PeopleService _PersonService;

        public PeopleController(PeopleService PersontService)
        {
            _PersonService = PersontService;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var people = await _PersonService.GetAllAsync();
            return Ok(ApiEnvelope<IEnumerable<PeopleDto>>
                .Ok(people,"تم الجلب بنجاح",ctx: HttpContext));
        }

        [HttpGet("GetById/{Id}")]
        public async Task<IActionResult> GetById(int Id)
        {
            var Person = await _PersonService.GetByIdAsync(Id);

            return Person != null 
                ? Ok(ApiEnvelope<PeopleDto>.Ok(Person, "تم الجلب بنجاح", ctx: HttpContext)) 
                : NotFound(ApiEnvelope<PeopleDto>.Fail("لم يتم الجلب", 404, "الشخص غير موجود", ctx: HttpContext));
        }

        [HttpPost("AddOne")]
        public async Task<IActionResult> AddNewOne([FromBody] PeopleDto dto)
        {
            int NewID = await _PersonService.AddOneAsync(dto);
            return NewID > 0
                ? Ok(ApiEnvelope<int>.Ok(NewID, "تم الاضافة بنجاح", ctx: HttpContext))
                : BadRequest(ApiEnvelope<int>.Fail("فشلت الاضافة", 400, ctx: HttpContext));
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromBody] PeopleDto dto)
        {

            bool isUpdated = await _PersonService.UpdateAsync(dto);
            return isUpdated
                ? Ok(ApiEnvelope<string>.Ok("تم التحديث بنجاح", ctx: HttpContext))
                : BadRequest(ApiEnvelope<PeopleDto>.Fail("فشلت عملية التحديث", 400, ctx: HttpContext));
        }
        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool isDeleted = await _PersonService.DeleteAsync(id);
           
            return isDeleted
                ? Ok(ApiEnvelope<string>.Ok("تم الحذف بنجاح", ctx: HttpContext))
                : BadRequest(ApiEnvelope<string>.Fail("فشلت عملية الحذف", 400, ctx: HttpContext));
        }
    }
}