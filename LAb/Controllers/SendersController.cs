using LAB_Buisness.DTOs;
using LAB_Buisness.Exceptions;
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
        public async Task<IActionResult> GetAll(int numpage)
        {
            var senders = await _senderService.GetAllAsync(numpage);
            return Ok(ApiEnvelope<IEnumerable<SendersDto>>
                .Ok(senders,"تم بنجاح.",ctx: HttpContext));
        }

        [HttpGet("GetById{id}")]
        public async Task<IActionResult> GetSenderById(short id)
        {
            var sender = await _senderService.GetByIdAsync(id);
            return sender == null
                ? NotFound(ApiEnvelope<SendersDto>.Fail("Sender not Found!",
                StatusCodes.Status404NotFound, "Sender not Found!", ctx: HttpContext))
                : Ok(ApiEnvelope<SendersDto>.Ok(sender,"تم بنجاح", ctx: HttpContext));
        }

        [HttpPost("Add")]
        public async Task<IActionResult> AddNew([FromBody] SendersDto dto)
        {
            int? addSender = await _senderService.AddAsync(dto);
            return addSender == null
                ? BadRequest(ApiEnvelope<SendersDto>.Fail("Sender not Added!",
                StatusCodes.Status400BadRequest, "Sender not Added!", ctx: HttpContext))
                : Ok(ApiEnvelope<int?>.Ok(addSender, "تم الاضافة بنجاح.", ctx: HttpContext));
        }

        [HttpPut("Update")]
        public async Task<IActionResult> UpdateSender([FromBody] SendersDto sender)
        {
            bool updatedSender = await _senderService.UpdateAsync(sender);
            return !updatedSender
                ? BadRequest(ApiEnvelope<SendersDto>.Fail("Sender not Updated!",
                StatusCodes.Status400BadRequest, "Sender not Updated!", ctx: HttpContext))
                : Ok(ApiEnvelope<SendersDto>.Ok(sender, "تم التحديث بنجاح.", ctx: HttpContext));
        }

        [HttpDelete("Delete{id}")]
        public async Task<IActionResult> DeleteSender(short id)
        {
            bool result = await _senderService.DeleteAsync(id);
            return !result
                ? BadRequest(ApiEnvelope<SendersDto>.Fail("Sender not Deleted!",
                StatusCodes.Status400BadRequest, "Sender not Deleted!", ctx: HttpContext))
                : Ok(ApiEnvelope<bool>.Ok(result, "تم الحذف بنجاح.", ctx: HttpContext));
        }

        [HttpGet("GetByName{name}")]
        public async Task<IActionResult> GetByName(string name)
        {
            var sender = await _senderService.GetByNameAsync(name);
            return sender == null
                ? NotFound(ApiEnvelope<SendersDto>.Fail("Sender not Found!",
                StatusCodes.Status404NotFound, "Sender not Found!", ctx: HttpContext))
                : Ok(ApiEnvelope<SendersDto>.Ok(sender, "تم بنجاح", ctx: HttpContext));
        }
    }
}