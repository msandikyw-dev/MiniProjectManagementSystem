using MiniProjectManagementSystem.Shared;

namespace MiniProjectManagementSystem.Domain.Features.Project;

public class ProjectModels
{
    public class ProjectDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int CreatedUserId { get; set; }
        public string CreatedUserName { get; set; } = string.Empty;
        public bool IsArchived { get; set; }
    }

    public class CreateProjectRequest
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int CreatedUserId { get; set; }
    }

    public class CreateProjectResponse : BaseResponse<ProjectDto> { }

    public class UpdateProjectRequest
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsArchived { get; set; }
    }

    public class UpdateProjectResponse : BaseResponse<ProjectDto> { }

    public class DeleteProjectRequest
    {
        public int Id { get; set; }
    }

    public class DeleteProjectResponse : BaseResponse { }

    public class ProjectListResponse : BaseResponse<List<ProjectDto>> { }
}
