using Microsoft.AspNetCore.Mvc;
using MiniProjectManagementSystem.Domain.Features.TaskAssignment;
using static MiniProjectManagementSystem.Domain.Features.TaskAssignment.TaskAssignmentModels;

namespace MiniProjectManagementSystem.WebApp.Controllers.TaskAssignment;

public class TaskAssignmentsController : Controller
{
    private readonly ITaskAssignmentService _taskAssignmentService;

    public TaskAssignmentsController(ITaskAssignmentService taskAssignmentService)
    {
        _taskAssignmentService = taskAssignmentService;
    }

    public async Task<IActionResult> Index(int? taskId = null, int? userId = null)
    {
        var result = await _taskAssignmentService.TaskAssignmentListAsync(taskId, userId);
        ViewBag.TaskId = taskId;
        ViewBag.UserId = userId;
        return View(result);
    }

    public IActionResult Create(int? taskId = null)
    {
        return View(new CreateTaskAssignmentRequest { TaskId = taskId ?? 0 });
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateTaskAssignmentRequest request)
    {
        var result = await _taskAssignmentService.CreateTaskAssignmentAsync(request);
        if (result.Success)
        {
            return RedirectToAction(nameof(Index), new { taskId = request.TaskId });
        }
        ModelState.AddModelError("", result.Message);
        return View(request);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _taskAssignmentService.DeleteTaskAssignmentAsync(new DeleteTaskAssignmentRequest { Id = id });
        return RedirectToAction(nameof(Index));
    }
}
