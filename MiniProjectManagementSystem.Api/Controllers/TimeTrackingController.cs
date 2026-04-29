using Microsoft.AspNetCore.Mvc;
using MiniProjectManagementSystem.Domain.Features.TimeTracking;
using static MiniProjectManagementSystem.Domain.Features.TimeTracking.TimeTrackingModels;

namespace MiniProjectManagementSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TimeTrackingController : ControllerBase
{
    private readonly ITimeTrackingService _timeTrackingService;

    public TimeTrackingController(ITimeTrackingService timeTrackingService)
    {
        _timeTrackingService = timeTrackingService;
    }

    [HttpGet]
    public async Task<IActionResult> GetTimeLogs([FromQuery] int? taskId, [FromQuery] int? userId)
    {
        var result = await _timeTrackingService.TimeLogListAsync(taskId, userId);
        return Ok(result);
    }

    [HttpGet("project/{projectId}")]
    public async Task<IActionResult> GetTimeLogsByProject(int projectId)
    {
        var result = await _timeTrackingService.GetTimeLogByProjectIdAsync(projectId);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateTimeLog([FromBody] CreateTimeLogRequest request)
    {
        var result = await _timeTrackingService.CreateTimeLogAsync(request);
        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTimeLog(int id, [FromBody] UpdateTimeLogRequest request)
    {
        if (id != request.Id)
        {
            return BadRequest("ID mismatch");
        }
        var result = await _timeTrackingService.UpdateTimeLogAsync(request);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTimeLog(int id)
    {
        var result = await _timeTrackingService.DeleteTimeLogAsync(new DeleteTimeLogRequest { Id = id });
        return Ok(result);
    }
}
