using MiniProjectManagementSystem.Shared;

namespace MiniProjectManagementSystem.Domain.Features.Task;

public class TaskModels
{
    public class TaskDto
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? Priority { get; set; }
        public DateTime? DueDate { get; set; }
        public int CreatedUserId { get; set; }
        public string CreatedUserName { get; set; } = string.Empty;
    }

    public class CreateTaskRequest
    {
        public int ProjectId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Status { get; set; } = "Pending";
        public string? Priority { get; set; }
        public DateTime? DueDate { get; set; }
        public int CreatedUserId { get; set; }
    }

    public class CreateTaskResponse : BaseResponse<TaskDto> { }

    public class UpdateTaskRequest
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? Priority { get; set; }
        public DateTime? DueDate { get; set; }
    }

    public class UpdateTaskResponse : BaseResponse<TaskDto> { }

    public class DeleteTaskRequest
    {
        public int Id { get; set; }
    }

    public class DeleteTaskResponse : BaseResponse { }

    public class TaskListResponse : BaseResponse<List<TaskDto>> { }
}
