using MiniProjectManagementSystem.Domain.Features.TaskAssignment;
using static MiniProjectManagementSystem.Domain.Features.TaskAssignment.TaskAssignmentModels;

namespace MiniProjectManagementSystem.WebApp.Service.TaskAssignment;

public class TaskAssignmentApiService : ITaskAssignmentService
{
    private readonly ITaskAssignmentApiClient _api;

    public TaskAssignmentApiService(ITaskAssignmentApiClient api)
    {
        _api = api;
    }

    public Task<TaskAssignmentListResponse> TaskAssignmentListAsync(int? taskId = null, int? userId = null) => _api.GetTaskAssignmentsAsync(taskId, userId);
    public Task<CreateTaskAssignmentResponse> CreateTaskAssignmentAsync(CreateTaskAssignmentRequest request) => _api.CreateTaskAssignmentsAsync(request);
    public Task<DeleteTaskAssignmentResponse> DeleteTaskAssignmentAsync(DeleteTaskAssignmentRequest request) => _api.DeleteTaskAssignmentAsync(request.Id);
}
