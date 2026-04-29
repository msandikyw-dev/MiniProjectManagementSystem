using Microsoft.AspNetCore.Mvc;
using MiniProjectManagementSystem.Domain.Features.Project;
using static MiniProjectManagementSystem.Domain.Features.Project.ProjectModels;

namespace MiniProjectManagementSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;

    public ProjectsController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    [HttpGet]
    public async Task<IActionResult> GetProjects()
    {
        var result = await _projectService.ProjectListAsync();
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateProject([FromBody] CreateProjectRequest request)
    {
        var result = await _projectService.CreateProjectAsync(request);
        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProject(int id, [FromBody] UpdateProjectRequest request)
    {
        if (id != request.Id)
        {
            return BadRequest("ID mismatch");
        }
        var result = await _projectService.UpdateProjectAsync(request);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProject(int id)
    {
        var result = await _projectService.DeleteProjectAsync(new DeleteProjectRequest { Id = id });
        return Ok(result);
    }
}
