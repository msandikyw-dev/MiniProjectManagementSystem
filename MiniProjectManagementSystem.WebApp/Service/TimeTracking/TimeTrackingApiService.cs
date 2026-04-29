using MiniProjectManagementSystem.Domain.Features.TimeTracking;
using static MiniProjectManagementSystem.Domain.Features.TimeTracking.TimeTrackingModels;

namespace MiniProjectManagementSystem.WebApp.Service.TimeTracking;

public class TimeTrackingApiService : ITimeTrackingService
{
    private readonly ITimeTrackingApiClient _api;

    public TimeTrackingApiService(ITimeTrackingApiClient api)
    {
        _api = api;
    }

    public Task<TimeLogListResponse> TimeLogListAsync(int? taskId = null, int? userId = null) => _api.GetTimeLogsAsync(taskId, userId);
    public Task<TimeLogListResponse> GetTimeLogByProjectIdAsync(int projectId) => _api.GetTimeLogsByProjectAsync(projectId);
    public Task<CreateTimeLogResponse> CreateTimeLogAsync(CreateTimeLogRequest request) => _api.CreateTimeLogAsync(request);
    public Task<UpdateTimeLogResponse> UpdateTimeLogAsync(UpdateTimeLogRequest request) => _api.UpdateTimeLogAsync(request.Id, request);
    public Task<DeleteTimeLogResponse> DeleteTimeLogAsync(DeleteTimeLogRequest request) => _api.DeleteTimeLogAsync(request.Id);
}
