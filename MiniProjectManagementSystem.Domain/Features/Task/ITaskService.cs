using static MiniProjectManagementSystem.Domain.Features.Task.TaskModels;

namespace MiniProjectManagementSystem.Domain.Features.Task;

public interface ITaskService
{
    Task<CreateTaskResponse> CreateTaskAsync(CreateTaskRequest request);
    Task<UpdateTaskResponse> UpdateTaskAsync(UpdateTaskRequest request);
    Task<DeleteTaskResponse> DeleteTaskAsync(DeleteTaskRequest request);
    Task<TaskListResponse> TaskListAsync(int? projectId = null);
}
