using LAB_Buisness.DTOs;
using LAB_Buisness.Exceptions;
using LAB_Buisness.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LAb.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ActivityLogController : ControllerBase
{
    private readonly ActivityLogService _activityLogService;

    public ActivityLogController(ActivityLogService activityLogService)
    {
        _activityLogService = activityLogService;
    }

    [HttpGet("GetAll{numpage}")]
    public async Task<IActionResult> GetAll(short numpage)
    {
        var logs = await _activityLogService.GetAllAsync(numpage);
        return Ok(ApiEnvelope<IEnumerable<ActivityLogsDto>>
            .Ok(logs, "تم الجلب بنجاح.", ctx: HttpContext));
    }

    [HttpGet("GetById/{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var log = await _activityLogService.GetByIdAsync(id);
        if (log is null)
            return NotFound(ApiEnvelope<object>.Fail("الحدث غير موجود.", 404, error: "NotFound", ctx: HttpContext));

        return Ok(ApiEnvelope<ActivityLogsDto>.Ok(log, "تم الجلب بنجاح.", ctx: HttpContext));
    }

    [HttpPost("Add")]
    public async Task<IActionResult> Add([FromBody] ActivityLogsDto log)
    {
        int createdLog = await _activityLogService.AddAsync(log);
        return Ok(ApiEnvelope<object>
            .Ok(new { id = createdLog }, "تمت الإضافة بنجاح.", StatusCodes.Status201Created, HttpContext));
    }

    [HttpPut("Update")]
    public async Task<IActionResult> Update([FromBody] ActivityLogsDto log)
    {
        bool isUpdated = await _activityLogService.UpdateAsync(log);
        return isUpdated ? Ok(ApiEnvelope<object>.Ok(null, "تم التعديل بنجاح.", ctx: HttpContext))
            : NotFound(ApiEnvelope<object>.Fail("العنصر غير موجود.", 404, "Not Found", ctx: HttpContext));
    }

    [HttpDelete("Delete/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        bool isDeleted = await _activityLogService.DeleteAsync(id);
       return isDeleted 
            ? Ok(ApiEnvelope<object>.Ok(null, "تم الحذف بنجاح.", ctx: HttpContext)) 
            : NotFound(ApiEnvelope<object>.Fail("العنصر غير موجود.", 404, "Not Found", ctx: HttpContext));
    }

    [HttpGet("GetByUserName/{userName}")]
    public async Task<IActionResult> GetByUserName(string userName)
    {
        var logs = await _activityLogService.GetByUserNameAsync(userName);

        return logs is null
            ? NotFound(ApiEnvelope<object>.Fail("لا توجد سجلات لهذا المستخدم.", 404, error: "Not Found", ctx: HttpContext))
            : Ok(ApiEnvelope<IEnumerable<ActivityLogsDto>>.Ok(logs, "تم الجلب بنجاح.", ctx: HttpContext));
    }

    [HttpGet("GetByDevies/{device}")]
    public async Task<IActionResult> GetByDevice(string device)
    {
        var logs = await _activityLogService.GetByDeviceAsync(device);
        return logs is null
            ? NotFound(ApiEnvelope<object>.Fail("لا توجد سجلات لهذا الجهاز.", 404, error: "Not Found", ctx: HttpContext))
            : Ok(ApiEnvelope<IEnumerable<ActivityLogsDto>>.Ok(logs, "تم الجلب بنجاح.", ctx: HttpContext));
    }

    [HttpGet("GetByRangeDate")]
    public async Task<IActionResult> GetByRangeDate(DateTime startDate, DateTime endDate)
    {
        var logs = await _activityLogService.GetByDateRangeAsync(startDate, endDate);
        return logs is null
            ? NotFound(ApiEnvelope<object>.Fail("لا توجد سجلات في هذا النطاق الزمني.", 404, error: "Not Found", ctx: HttpContext))
            : Ok(ApiEnvelope<IEnumerable<ActivityLogsDto>>.Ok(logs, "تم الجلب بنجاح.", ctx: HttpContext));
    }
}