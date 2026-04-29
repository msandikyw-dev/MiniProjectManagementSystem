using Microsoft.AspNetCore.Mvc;
using MiniProjectManagementSystem.Domain.Features.Task;
using static MiniProjectManagementSystem.Domain.Features.Task.TaskModels;

namespace MiniProjectManagementSystem.WebApp.Controllers.Task;

public class TasksController : Controller
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    public async Task<IActionResult> Index(int? projectId = null)
    {
        var result = await _taskService.TaskListAsync(projectId);
        ViewBag.ProjectId = projectId;
        return View(result);
    }

    public IActionResult Create(int? projectId = null)
    {
        return View(new CreateTaskRequest { ProjectId = projectId ?? 0 });
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateTaskRequest request)
    {
        var result = await _taskService.CreateTaskAsync(request);
        if (result.Success)
        {
            return RedirectToAction(nameof(Index), new { projectId = request.ProjectId });
        }
        ModelState.AddModelError("", result.Message);
        return View(request);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var tasks = await _taskService.TaskListAsync(null);
        var task = tasks.Data?.FirstOrDefault(t => t.Id == id);
        if (task == null) return NotFound();

        var request = new UpdateTaskRequest
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Status = task.Status,
            Priority = task.Priority,
            DueDate = task.DueDate
        };
        return View(request);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(UpdateTaskRequest request)
    {
        var result = await _taskService.UpdateTaskAsync(request);
        if (result.Success)
        {
            return RedirectToAction(nameof(Index));
        }
        ModelState.AddModelError("", result.Message);
        return View(request);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _taskService.DeleteTaskAsync(new DeleteTaskRequest { Id = id });
        return RedirectToAction(nameof(Index));
    }
}
