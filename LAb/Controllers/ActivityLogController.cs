using LAB_Buisness.DTOs;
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

    [HttpGet("GetAll")]
    public async Task<IActionResult> GetAll()
    {
        var logs = await _activityLogService.GetAllAsync();
        return Ok(logs);
    }

    [HttpGet("GetById/{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var log = await _activityLogService.GetByIdAsync(id);
        if (log is null)
        {
            return NotFound("Action is not Found");
        }
        return Ok(log);
    }

    [HttpPost("Add")]
    public async Task<IActionResult> Add([FromBody] ActivityLogsDto log)
    {
        int createdLog = await _activityLogService.AddAsync(log);
        return createdLog > 0 ? Ok(createdLog) : BadRequest("Action Adding Found");
    }

    [HttpPut("Update")]
    public async Task<IActionResult> Update([FromBody] ActivityLogsDto log)
    {
        bool isUpdated = await _activityLogService.UpdateAsync(log);
        return isUpdated ? Ok("Action Updated Successfully") : BadRequest("Action Updated Found");
    }

    [HttpDelete("Delete/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        bool isDeleted = await _activityLogService.DeleteAsync(id);
        return isDeleted ? Ok("Action Deleted Successfully") : BadRequest("Action Deleting Found");
    }

    [HttpGet("GetByUserName/{userName}")]
    public async Task<IActionResult> GetByUserName(string userName)
    {
        var logs = await _activityLogService.GetByUserNameAsync(userName);

        return logs == null ? NotFound("No logs found for the specified user.") : Ok(logs);
    }

    [HttpGet("GetByDevies/{device}")]
    public async Task<IActionResult> GetByDevice(string device)
    {
        var logs = await _activityLogService.GetByDeviceAsync(device);
        return logs is null ? NotFound("No logs found for the specified device.") : Ok(logs);
    }

    [HttpGet("GetByRangeDate")]
    public async Task<IActionResult> GetByRangeDate(DateTime startDate, DateTime endDate)
    {
        var logs = await _activityLogService.GetByDateRangeAsync(startDate, endDate);
        return logs is null ? NotFound("No logs found for the specified date range.") : Ok(logs);
    }
}