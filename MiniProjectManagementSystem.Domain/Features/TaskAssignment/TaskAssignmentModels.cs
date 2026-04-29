using MiniProjectManagementSystem.Shared;

namespace MiniProjectManagementSystem.Domain.Features.TaskAssignment;

public class TaskAssignmentModels
{
    public class TaskAssignmentDto
    {
        public int Id { get; set; }
        public int TaskId { get; set; }
        public string TaskTitle { get; set; } = string.Empty;
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class CreateTaskAssignmentRequest
    {
        public int TaskId { get; set; }
        public List<int> UserIds { get; set; } = new List<int>();
    }

    public class CreateTaskAssignmentResponse : BaseResponse { }

    public class DeleteTaskAssignmentRequest
    {
        public int Id { get; set; }
    }

    public class DeleteTaskAssignmentResponse : BaseResponse { }

    public class TaskAssignmentListResponse : BaseResponse<List<TaskAssignmentDto>> { }
}
