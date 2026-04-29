using static MiniProjectManagementSystem.Domain.Features.TaskAssignment.TaskAssignmentModels;

namespace MiniProjectManagementSystem.Domain.Features.TaskAssignment;

public interface ITaskAssignmentService
{
    Task<CreateTaskAssignmentResponse> CreateTaskAssignmentAsync(CreateTaskAssignmentRequest request);
    Task<DeleteTaskAssignmentResponse> DeleteTaskAssignmentAsync(DeleteTaskAssignmentRequest request);
    Task<TaskAssignmentListResponse> TaskAssignmentListAsync(int? taskId = null, int? userId = null);
}
