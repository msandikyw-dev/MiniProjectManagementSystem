using static MiniProjectManagementSystem.Domain.Features.Project.ProjectModels;

namespace MiniProjectManagementSystem.Domain.Features.Project;

public interface IProjectService
{
    Task<CreateProjectResponse> CreateProjectAsync(CreateProjectRequest request);
    Task<UpdateProjectResponse> UpdateProjectAsync(UpdateProjectRequest request);
    Task<DeleteProjectResponse> DeleteProjectAsync(DeleteProjectRequest request);
    Task<ProjectListResponse> ProjectListAsync();
}
