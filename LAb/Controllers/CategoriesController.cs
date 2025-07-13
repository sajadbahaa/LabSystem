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

        [HttpGet("GetById/{Id}")]
        public async Task<IActionResult> GetById(ushort Id)
        {
            var categor = await _categoriesService.GetByIdAsync(Id);
            if (categor == null)
                return BadRequest("Category Not Found!");

            return Ok(categor);
        }

        [HttpPost("AddOne")]
        public async Task<IActionResult> AddNewOne([FromBody] CategoriesDtos dto)
        {
                ushort ? addedCategory = await _categoriesService.AddAsync(dto);

                if (addedCategory ==null)
                    return BadRequest("Failled Add Category Because Can not add Category Twice");

                return Ok(new { CategoryID = addedCategory });
  
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromBody] CategoriesDtos dto)
        {
                bool isUpdated = await _categoriesService.UpdateAsync(dto);

                if (!isUpdated)
                    return NotFound("Can not repeat update Category Already Exist");

                return Ok("Category updated successfully");

        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(ushort id)
        {

            bool isDeleted = await _categoriesService.DeleteAsync(id);

            if (!isDeleted)
                return NotFound("Category not found");

            return Ok("Category deleted successfully");
        }
    }
}
