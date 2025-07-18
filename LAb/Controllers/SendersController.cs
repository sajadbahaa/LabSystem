//using LAB_Buisness.DTOs;
//using LAB_Buisness.Services;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace LAb.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class SendersController : ControllerBase
//    {
//       private readonly SenderService _senderService;
//        public SendersController(SenderService senderService)
//        {
//            _senderService = senderService;
//        }

//        [HttpGet("GetAll")]
//        public async Task<IActionResult> GetAll()
//        {
//            var senders = await _senderService.GetAllAsync();
//            if (senders == null || !senders.Any())
//            {
//                return NotFound("No senders found.");
//            }
//            return Ok(senders);
//        }

//        [HttpGet("GetById{id}")]
//        public async Task<IActionResult> GetSenderById(short id)
//        {
//            var sender = await _senderService.GetByIdAsync(id);
//            if (sender == null)
//            {
//                return NotFound("No senders found.");
//            }
//            return Ok(sender);
//        }

//        [HttpPost("Add")]
//        public async Task<IActionResult> AddNew([FromBody] SenderDto dto)
//        {
//            int addSender = await _senderService.AddAsync(dto);
//            return Ok(new { PersonID = addSender});
//        }

//        [HttpPut("Update")]
//        public async Task<IActionResult> UpdateSender([FromBody] SenderDto sender)
//        {
//            bool updatedSender = await _senderService.UpdateAsync(sender);
//            if (updatedSender == false)
//            {
//                return NotFound("Sender is not update");
//            }
//            return Ok("Sender Update Successfully.");
//        }

//        [HttpDelete("Delete{id}")]
//        public async Task<IActionResult> DeleteSender(short id)
//        {
//            bool result = await _senderService.DeleteAsync(id);
//            if (!result)
//            {
//                return NotFound("Sender is not deleted");
//            }
//            return Ok("Sender Deleted Successfully.");
//        }

//    }
//}
