using LAB_Buisness.DTOs;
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
            return  people.Count()>0? Ok(people) : BadRequest("Not Found");
        }

        [HttpGet("GetById/{Id}")]
        public async Task<IActionResult> GetById(int Id)
        {
            var Person = await _PersonService.GetByIdAsync(Id);
            
            return Person==null?BadRequest("Not Found"):  Ok(Person);
        }

        [HttpPost("AddOne")]
        public async Task<IActionResult> AddNewOne([FromBody] AddPeopleDto dto)
        {
            int? NewID = await _PersonService.AddOneAsync(dto);

            if (!NewID.HasValue)
                return BadRequest("Person data is null");

            return Ok(new { PersonID = NewID });
        }

        [HttpPut("Update/{id}")]
        public async Task<IActionResult> Update([FromBody] UpdatePeopleDto dto,int id)
        {

            bool isUpdated = await _PersonService.UpdateAsync(dto,id);
            return isUpdated? Ok("Person updated successfully"):BadRequest("Failled Update");
        }
        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool isDeleted = await _PersonService.DeleteAsync(id);
           
            return isDeleted? Ok("Person deleted successfully"):BadRequest("Failled Deleted");
        }

    }
}
