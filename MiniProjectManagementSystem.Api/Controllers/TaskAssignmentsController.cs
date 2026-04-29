using Microsoft.AspNetCore.Mvc;
using MiniProjectManagementSystem.Domain.Features.TaskAssignment;
using static MiniProjectManagementSystem.Domain.Features.TaskAssignment.TaskAssignmentModels;

namespace MiniProjectManagementSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TaskAssignmentsController : ControllerBase
{
    private readonly ITaskAssignmentService _taskAssignmentService;

    public TaskAssignmentsController(ITaskAssignmentService taskAssignmentService)
    {
        _taskAssignmentService = taskAssignmentService;
    }

    [HttpGet]
    public async Task<IActionResult> GetTaskAssignments([FromQuery] int? taskId, [FromQuery] int? userId)
    {
        var result = await _taskAssignmentService.TaskAssignmentListAsync(taskId, userId);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateTaskAssignments([FromBody] CreateTaskAssignmentRequest request)
    {
        var result = await _taskAssignmentService.CreateTaskAssignmentAsync(request);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTaskAssignment(int id)
    {
        var result = await _taskAssignmentService.DeleteTaskAssignmentAsync(new DeleteTaskAssignmentRequest { Id = id });
        return Ok(result);
    }
}
