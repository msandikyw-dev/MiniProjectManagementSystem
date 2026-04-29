using MiniProjectManagementSystem.Shared;
using Refit;
using static MiniProjectManagementSystem.Domain.Features.TaskAssignment.TaskAssignmentModels;

namespace MiniProjectManagementSystem.WebApp.Service.TaskAssignment;

public interface ITaskAssignmentApiClient
{
    [Get("/api/taskassignments")]
    Task<TaskAssignmentListResponse> GetTaskAssignmentsAsync(int? taskId = null, int? userId = null);

    [Post("/api/taskassignments")]
    Task<CreateTaskAssignmentResponse> CreateTaskAssignmentsAsync([Body] CreateTaskAssignmentRequest request);

    [Delete("/api/taskassignments/{id}")]
    Task<DeleteTaskAssignmentResponse> DeleteTaskAssignmentAsync(int id);
}
