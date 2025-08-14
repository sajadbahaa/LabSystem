using LAB_Buisness.DTOs;
using LAB_Buisness.Exceptions;
using LAB_Buisness.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LAb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly CategoriesService _categoriesService;

        public CategoriesController(CategoriesService categoriesService)
        {
            _categoriesService = categoriesService;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _categoriesService.GetAllAsync();
            return Ok(ApiEnvelope<IEnumerable<CategoriesDtos>>
                .Ok(categories, "تم الجلب بنجاح", ctx: HttpContext));
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(short id)
        {
            var categor = await _categoriesService.GetByIdAsync(id);
            return categor is null
                ? NotFound(ApiEnvelope<CategoriesDtos>.Fail("Category not found.", StatusCodes.Status404NotFound, ctx: HttpContext))
                : Ok(ApiEnvelope<CategoriesDtos>.Ok(categor, "تم الجلب بنجاح.", ctx: HttpContext));
        }

        [HttpPost("AddOne")]
        public async Task<IActionResult> AddNewOne([FromBody] CategoriesDtos dto)
        {
            short ? addedCategory = await _categoriesService.AddAsync(dto);
           return addedCategory is null
                ? BadRequest(ApiEnvelope<short?>.Fail("Failed to add category.", StatusCodes.Status400BadRequest, ctx: HttpContext))
                : Ok(ApiEnvelope<short?>.Ok(addedCategory, "تم الاضافة بنجاح.", ctx: HttpContext));
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromBody] CategoriesDtos dto )
        {
            bool isUpdated = await _categoriesService.UpdateAsync(dto);

            return !isUpdated
                ? BadRequest(ApiEnvelope<bool>.Fail("Failed to update category.", StatusCodes.Status400BadRequest, ctx: HttpContext))
                : Ok(ApiEnvelope<bool>.Ok(isUpdated, "تم التحديث بنجاح.", ctx: HttpContext));
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(short id)
        {
            bool isDeleted = await _categoriesService.DeleteAsync(id);
           return !isDeleted
                ? BadRequest(ApiEnvelope<bool>.Fail("Failed to delete category.", StatusCodes.Status400BadRequest, ctx: HttpContext))
                : Ok(ApiEnvelope<bool>.Ok(isDeleted, "تم الحذف بنجاح.", ctx: HttpContext));
        }
    }
}