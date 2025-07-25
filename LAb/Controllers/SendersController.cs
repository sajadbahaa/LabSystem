using LAB_Buisness.DTOs;
using LAB_Buisness.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LAb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SendersController : ControllerBase
    {
        private readonly SenderService _senderService;
        public SendersController(SenderService senderService)
        {
            _senderService = senderService;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var senders = await _senderService.GetAllAsync();
            return Ok(senders);
        }

        [HttpGet("GetById{id}")]
        public async Task<IActionResult> GetSenderById(short id)
        {
            var sender = await _senderService.GetByIdAsync(id);
            return sender==null?NotFound("Not Found"): Ok(sender);
        }

        [HttpPost("Add")]
        public async Task<IActionResult> AddNew([FromBody] SendersDto dto)
        {
            int ? addSender = await _senderService.AddAsync(dto);
            return addSender == null?BadRequest("Failled Adding "):  Ok(new { SenderID = addSender });
         }

        [HttpPut("Update/{id}")]
        public async Task<IActionResult> UpdateSender([FromBody] SendersDto sender)
        {
            bool updatedSender = await _senderService.UpdateAsync(sender);
            return !updatedSender ? NotFound("Sender is not update"):Ok("Sender Update Successfully.");
        }

        [HttpDelete("Delete{id}")]
        public async Task<IActionResult> DeleteSender(short id)
        {
            bool result = await _senderService.DeleteAsync(id);
            
            return !result ? NotFound("Sender is not deleted"): Ok("Sender Deleted Successfully.");
        }

        [HttpGet("GetByName{name}")]
        public async Task<IActionResult> GetByName(string name)
        {
            var sender = await _senderService.GetByNameAsync(name);
            return sender == null ? BadRequest("Sender not Found!") : Ok(sender);
        }
    }
}
