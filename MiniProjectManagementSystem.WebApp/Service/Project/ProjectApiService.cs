using MiniProjectManagementSystem.Domain.Features.Project;
using static MiniProjectManagementSystem.Domain.Features.Project.ProjectModels;

namespace MiniProjectManagementSystem.WebApp.Service.Project;

public class ProjectApiService : IProjectService
{
    private readonly IProjectApiClient _api;

    public ProjectApiService(IProjectApiClient api)
    {
        _api = api;
    }

    public Task<ProjectListResponse> ProjectListAsync() => _api.GetProjectsAsync();
    public Task<CreateProjectResponse> CreateProjectAsync(CreateProjectRequest request) => _api.CreateProjectAsync(request);
    public Task<UpdateProjectResponse> UpdateProjectAsync(UpdateProjectRequest request) => _api.UpdateProjectAsync(request.Id, request);
    public Task<DeleteProjectResponse> DeleteProjectAsync(DeleteProjectRequest request) => _api.DeleteProjectAsync(request.Id);
}
