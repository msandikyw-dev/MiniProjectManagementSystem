using MiniProjectManagementSystem.Shared;
using Refit;
using static MiniProjectManagementSystem.Domain.Features.Task.TaskModels;

namespace MiniProjectManagementSystem.WebApp.Service.Task;

public interface ITaskApiClient
{
    [Get("/api/tasks")]
    Task<TaskListResponse> GetTasksAsync(int? projectId = null);

    [Post("/api/tasks")]
    Task<CreateTaskResponse> CreateTaskAsync([Body] CreateTaskRequest request);

    [Put("/api/tasks/{id}")]
    Task<UpdateTaskResponse> UpdateTaskAsync(int id, [Body] UpdateTaskRequest request);

    [Delete("/api/tasks/{id}")]
    Task<DeleteTaskResponse> DeleteTaskAsync(int id);
}
