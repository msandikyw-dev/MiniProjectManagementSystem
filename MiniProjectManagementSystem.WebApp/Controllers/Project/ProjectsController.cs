using Microsoft.AspNetCore.Mvc;
using MiniProjectManagementSystem.Domain.Features.Project;
using static MiniProjectManagementSystem.Domain.Features.Project.ProjectModels;

namespace MiniProjectManagementSystem.WebApp.Controllers.Project;

public class ProjectsController : Controller
{
    private readonly IProjectService _projectService;

    public ProjectsController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    public async Task<IActionResult> Index()
    {
        var result = await _projectService.ProjectListAsync();
        return View(result);
    }

    public IActionResult Create()
    {
        return View(new CreateProjectRequest());
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateProjectRequest request)
    {
        var result = await _projectService.CreateProjectAsync(request);
        if (result.Success)
        {
            return RedirectToAction(nameof(Index));
        }
        ModelState.AddModelError("", result.Message);
        return View(request);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var projects = await _projectService.ProjectListAsync();
        var project = projects.Data?.FirstOrDefault(p => p.Id == id);
        if (project == null) return NotFound();

        var request = new UpdateProjectRequest
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            IsArchived = project.IsArchived
        };
        return View(request);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(UpdateProjectRequest request)
    {
        var result = await _projectService.UpdateProjectAsync(request);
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
        var result = await _projectService.DeleteProjectAsync(new DeleteProjectRequest { Id = id });
        return RedirectToAction(nameof(Index));
    }
}
