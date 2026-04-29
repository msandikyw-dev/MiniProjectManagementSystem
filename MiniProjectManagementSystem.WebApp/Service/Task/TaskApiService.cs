using MiniProjectManagementSystem.Domain.Features.Task;
using static MiniProjectManagementSystem.Domain.Features.Task.TaskModels;

namespace MiniProjectManagementSystem.WebApp.Service.Task;

public class TaskApiService : ITaskService
{
    private readonly ITaskApiClient _api;

    public TaskApiService(ITaskApiClient api)
    {
        _api = api;
    }

    public Task<TaskListResponse> TaskListAsync(int? projectId = null) => _api.GetTasksAsync(projectId);
    public Task<CreateTaskResponse> CreateTaskAsync(CreateTaskRequest request) => _api.CreateTaskAsync(request);
    public Task<UpdateTaskResponse> UpdateTaskAsync(UpdateTaskRequest request) => _api.UpdateTaskAsync(request.Id, request);
    public Task<DeleteTaskResponse> DeleteTaskAsync(DeleteTaskRequest request) => _api.DeleteTaskAsync(request.Id);
}
