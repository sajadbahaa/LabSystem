using LAB_Buisness.DTOs;
using LAB_Buisness.Services;
using Microsoft.AspNetCore.Mvc;

namespace LAb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PeopleController : ControllerBase
    {
        private readonly PeopleService _peopleService;
       
        public PeopleController(PeopleService peopleService)
        {
            _peopleService = peopleService;
        }

        [HttpGet("GetAll")]
        public async Task<ActionResult<IEnumerable<FindPeopleDto>>> GetAll()
        {
            var people = await _peopleService.GetAllAsync();
            return Ok(people);
        }

        [HttpGet("GetById/{Id}")]
        public async Task<IActionResult> GetByID(int Id)
        {
            var people = await _peopleService.GetByIdAsync(Id);
            if (people == null) 
                return NotFound("People Not Found!");
            return Ok(people);
        }

        [HttpPatch("AddOne")]
        public async Task<IActionResult> AddNewOne([FromBody] AddPeopleDto dto)
        {
           int id = await _peopleService.AddAsync(dto);
            return Ok(new {PersonID = id });
        }

        [HttpDelete("Delete/{Id}")]
        public async Task<IActionResult> Delete(int Id)
        {
            bool result = await _peopleService.DeleteAsync(Id);
            if (!result)
                return NotFound("People is Not Deleted!");

            return Ok("People deleted Successfully.");
        }

        [HttpPut("Update/{id}")]
        public async Task<IActionResult> Update([FromBody] UpdatePeopleDto dto,int id)
        {
            bool result = await _peopleService.UpdateAsync(dto,id);

            if (!result)
                return BadRequest("People is Not Updated!");

            return Ok("People Updated Successfully.");
        }
    }
}
