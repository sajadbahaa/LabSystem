//using LAB_Buisness.DTOs;
//using LAB_Buisness.Services;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace LAb.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class CategoriesController : ControllerBase
//    {
//        private readonly CategoriesService _categoriesService;

//        public CategoriesController(CategoriesService categoriesService)
//        {
//            _categoriesService = categoriesService;
//        }

//        [HttpGet("GetAll")]
//        public async Task<IActionResult> GetAll()
//        {
//            var categories = await _categoriesService.GetAllAsync();
//            return categories.Count() > 0 ? Ok(categories) : NotFound("No Categores found");
//        }

//        [HttpGet("GetById/{PersonID}")]
//        public async Task<IActionResult> GetById(ushort PersonID)
//        {
//            var categor = await _categoriesService.GetByIdAsync(PersonID);
//            if (categor == null)
//                return BadRequest("Category Not Found!");

//            return Ok(categor);
//        }

//        [HttpPost("AddOne")]
//        public async Task<IActionResult> AddNewOne([FromBody] AddCategoriesDtos dto)
//        {
//                ushort ? addedCategory = await _categoriesService.AddAsync(dto);

//                if (addedCategory ==null)
//                    return BadRequest("Failled Add Category ");

//                return Ok(new { CategoryID = addedCategory });
  
//        }

//        [HttpPut("Update/{id}")]
//        public async Task<IActionResult> Update([FromBody] UpdateCategoriesDto dto,ushort id)
//        {
//                bool isUpdated = await _categoriesService.UpdateAsync(dto,id);

//                if (!isUpdated)
//                    return NotFound("Failled Update Category");

//                return Ok("Category updated successfully");

//        }

//        [HttpDelete("Delete/{id}")]
//        public async Task<IActionResult> Delete(ushort id)
//        {

//            bool isDeleted = await _categoriesService.DeleteAsync(id);

//            if (!isDeleted)
//                return NotFound("Category not found");

//            return Ok("Category deleted successfully");
//        }
//    }
//}
