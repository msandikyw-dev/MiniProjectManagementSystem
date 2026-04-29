using MiniProjectManagementSystem.Shared;
using Refit;
using static MiniProjectManagementSystem.Domain.Features.TimeTracking.TimeTrackingModels;

namespace MiniProjectManagementSystem.WebApp.Service.TimeTracking;

public interface ITimeTrackingApiClient
{
    [Get("/api/timetracking")]
    Task<TimeLogListResponse> GetTimeLogsAsync(int? taskId = null, int? userId = null);

    [Get("/api/timetracking/project/{projectId}")]
    Task<TimeLogListResponse> GetTimeLogsByProjectAsync(int projectId);

    [Post("/api/timetracking")]
    Task<CreateTimeLogResponse> CreateTimeLogAsync([Body] CreateTimeLogRequest request);

    [Put("/api/timetracking/{id}")]
    Task<UpdateTimeLogResponse> UpdateTimeLogAsync(int id, [Body] UpdateTimeLogRequest request);

    [Delete("/api/timetracking/{id}")]
    Task<DeleteTimeLogResponse> DeleteTimeLogAsync(int id);
}
