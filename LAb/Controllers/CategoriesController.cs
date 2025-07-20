using LAB_Buisness.DTOs;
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
            return categories.Count() > 0 ? Ok(categories) : NotFound("No Categores found");
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(short id)
        {
            var categor = await _categoriesService.GetByIdAsync(id);
            return categor == null ? BadRequest("Category Not Found!") : Ok(categor);
        }

        [HttpPost("AddOne")]
        public async Task<IActionResult> AddNewOne([FromBody] CategoriesDtos dto)
        {
            short ? addedCategory = await _categoriesService.AddAsync(dto);
            return addedCategory == null ?  BadRequest("Failled Add Category "):
                Ok(new { CategoryID = addedCategory });
        }

        [HttpPut("Update/{id}")]
        public async Task<IActionResult> Update([FromBody] CategoriesDtos dto, short id)
        {
            bool isUpdated = await _categoriesService.UpdateAsync(dto, id);

            return !isUpdated ? NotFound("Failled Update Category") :
                Ok("Category updated successfully");
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(short id)
        {

            bool isDeleted = await _categoriesService.DeleteAsync(id);
            return !isDeleted ? NotFound("Category not found"):
                Ok("Category deleted successfully");
        }
    }
}
