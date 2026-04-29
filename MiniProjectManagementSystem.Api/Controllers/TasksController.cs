using Microsoft.AspNetCore.Mvc;
using MiniProjectManagementSystem.Domain.Features.Task;
using static MiniProjectManagementSystem.Domain.Features.Task.TaskModels;

namespace MiniProjectManagementSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet]
    public async Task<IActionResult> GetTasks([FromQuery] int? projectId)
    {
        var result = await _taskService.TaskListAsync(projectId);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateTask([FromBody] CreateTaskRequest request)
    {
        var result = await _taskService.CreateTaskAsync(request);
        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTask(int id, [FromBody] UpdateTaskRequest request)
    {
        if (id != request.Id)
        {
            return BadRequest("ID mismatch");
        }
        var result = await _taskService.UpdateTaskAsync(request);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTask(int id)
    {
        var result = await _taskService.DeleteTaskAsync(new DeleteTaskRequest { Id = id });
        return Ok(result);
    }
}
