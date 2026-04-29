using Microsoft.AspNetCore.Mvc;
using MiniProjectManagementSystem.Domain.Features.TimeTracking;
using static MiniProjectManagementSystem.Domain.Features.TimeTracking.TimeTrackingModels;

namespace MiniProjectManagementSystem.WebApp.Controllers.TimeTracking;

public class TimeTrackingController : Controller
{
    private readonly ITimeTrackingService _timeTrackingService;

    public TimeTrackingController(ITimeTrackingService timeTrackingService)
    {
        _timeTrackingService = timeTrackingService;
    }

    public async Task<IActionResult> Index(int? taskId = null, int? userId = null)
    {
        var result = await _timeTrackingService.TimeLogListAsync(taskId, userId);
        ViewBag.TaskId = taskId;
        ViewBag.UserId = userId;
        return View(result);
    }

    public async Task<IActionResult> ProjectLogs(int projectId)
    {
        var result = await _timeTrackingService.GetTimeLogByProjectIdAsync(projectId);
        ViewBag.ProjectId = projectId;
        return View("Index", result);
    }

    public IActionResult Create(int? taskId = null, int? userId = null)
    {
        return View(new CreateTimeLogRequest 
        { 
            TaskId = taskId ?? 0, 
            UserId = userId ?? 0,
            LogDate = DateOnly.FromDateTime(DateTime.Today)
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateTimeLogRequest request)
    {
        var result = await _timeTrackingService.CreateTimeLogAsync(request);
        if (result.Success)
        {
            return RedirectToAction(nameof(Index), new { taskId = request.TaskId, userId = request.UserId });
        }
        ModelState.AddModelError("", result.Message);
        return View(request);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var logs = await _timeTrackingService.TimeLogListAsync(null, null);
        var log = logs.Data?.FirstOrDefault(l => l.Id == id);
        if (log == null) return NotFound();

        var request = new UpdateTimeLogRequest
        {
            Id = log.Id,
            LogDate = log.LogDate,
            HoursWorked = log.HoursWorked,
            Description = log.Description
        };
        return View(request);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(UpdateTimeLogRequest request)
    {
        var result = await _timeTrackingService.UpdateTimeLogAsync(request);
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
        var result = await _timeTrackingService.DeleteTimeLogAsync(new DeleteTimeLogRequest { Id = id });
        return RedirectToAction(nameof(Index));
    }
}
