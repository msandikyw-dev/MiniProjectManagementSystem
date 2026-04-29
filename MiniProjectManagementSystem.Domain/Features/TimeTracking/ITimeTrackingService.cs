using static MiniProjectManagementSystem.Domain.Features.TimeTracking.TimeTrackingModels;

namespace MiniProjectManagementSystem.Domain.Features.TimeTracking;

public interface ITimeTrackingService
{
    Task<CreateTimeLogResponse> CreateTimeLogAsync(CreateTimeLogRequest request);
    Task<UpdateTimeLogResponse> UpdateTimeLogAsync(UpdateTimeLogRequest request);
    Task<DeleteTimeLogResponse> DeleteTimeLogAsync(DeleteTimeLogRequest request);
    Task<TimeLogListResponse> TimeLogListAsync(int? taskId = null, int? userId = null);
    Task<TimeLogListResponse> GetTimeLogByProjectIdAsync(int projectId);
}
