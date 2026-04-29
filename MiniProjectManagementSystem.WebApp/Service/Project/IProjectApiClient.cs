using MiniProjectManagementSystem.Shared;
using Refit;
using static MiniProjectManagementSystem.Domain.Features.Project.ProjectModels;

namespace MiniProjectManagementSystem.WebApp.Service.Project;

public interface IProjectApiClient
{
    [Get("/api/projects")]
    Task<ProjectListResponse> GetProjectsAsync();

    [Post("/api/projects")]
    Task<CreateProjectResponse> CreateProjectAsync([Body] CreateProjectRequest request);

    [Put("/api/projects/{id}")]
    Task<UpdateProjectResponse> UpdateProjectAsync(int id, [Body] UpdateProjectRequest request);

    [Delete("/api/projects/{id}")]
    Task<DeleteProjectResponse> DeleteProjectAsync(int id);
}
