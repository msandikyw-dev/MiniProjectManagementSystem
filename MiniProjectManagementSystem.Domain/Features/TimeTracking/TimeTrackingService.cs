using Microsoft.EntityFrameworkCore;
using MiniProjectManagementSystem.Database.Entities;
using static MiniProjectManagementSystem.Domain.Features.TimeTracking.TimeTrackingModels;

namespace MiniProjectManagementSystem.Domain.Features.TimeTracking;

public class TimeTrackingService : ITimeTrackingService
{
    private readonly MiniProjectManagementDbContext _db;

    public TimeTrackingService(MiniProjectManagementDbContext db)
    {
        _db = db;
    }

    public async Task<CreateTimeLogResponse> CreateTimeLogAsync(CreateTimeLogRequest request)
    {
        var item = new TimeLog
        {
            TaskId = request.TaskId,
            UserId = request.UserId,
            LogDate = request.LogDate,
            HoursWorked = request.HoursWorked,
            Description = request.Description,
            CreatedAt = DateTime.Now
        };

        _db.TimeLogs.Add(item);
        await _db.SaveChangesAsync();

        return new CreateTimeLogResponse
        {
            Success = true,
            Message = "Time log created successfully.",
            Data = new TimeLogDto
            {
                Id = item.Id,
                TaskId = item.TaskId,
                UserId = item.UserId,
                LogDate = item.LogDate,
                HoursWorked = item.HoursWorked,
                Description = item.Description
            }
        };
    }

    public async Task<UpdateTimeLogResponse> UpdateTimeLogAsync(UpdateTimeLogRequest request)
    {
        var item = await _db.TimeLogs
            .FirstOrDefaultAsync(x => x.Id == request.Id);

        if (item == null)
        {
            return new UpdateTimeLogResponse
            {
                Success = false,
                Message = "Time log not found."
            };
        }

        item.LogDate = request.LogDate;
        item.HoursWorked = request.HoursWorked;
        item.Description = request.Description;
        item.UpdatedAt = DateTime.Now;

        await _db.SaveChangesAsync();

        return new UpdateTimeLogResponse
        {
            Success = true,
            Message = "Time log updated successfully.",
            Data = new TimeLogDto
            {
                Id = item.Id,
                TaskId = item.TaskId,
                UserId = item.UserId,
                LogDate = item.LogDate,
                HoursWorked = item.HoursWorked,
                Description = item.Description
            }
        };
    }

    public async Task<DeleteTimeLogResponse> DeleteTimeLogAsync(DeleteTimeLogRequest request)
    {
        var item = await _db.TimeLogs
            .FirstOrDefaultAsync(x => x.Id == request.Id);

        if (item == null)
        {
            return new DeleteTimeLogResponse
            {
                Success = false,
                Message = "Time log not found."
            };
        }

        item.IsDelete = true;
        item.UpdatedAt = DateTime.Now;

        await _db.SaveChangesAsync();

        return new DeleteTimeLogResponse
        {
            Success = true,
            Message = "Time log deleted successfully."
        };
    }

    public async Task<TimeLogListResponse> TimeLogListAsync(int? taskId = null, int? userId = null)
    {
        var query = _db.TimeLogs
            .Include(x => x.Task)
            .Include(x => x.User)
            .Where(x => !x.IsDelete);

        if (taskId.HasValue)
        {
            query = query.Where(x => x.TaskId == taskId.Value);
        }

        if (userId.HasValue)
        {
            query = query.Where(x => x.UserId == userId.Value);
        }

        var items = await query
            .Select(x => new TimeLogDto
            {
                Id = x.Id,
                TaskId = x.TaskId,
                TaskTitle = x.Task.Title,
                UserId = x.UserId,
                UserName = x.User.Username,
                LogDate = x.LogDate,
                HoursWorked = x.HoursWorked,
                Description = x.Description
            })
            .ToListAsync();

        return new TimeLogListResponse
        {
            Success = true,
            Message = "Success",
            Data = items
        };
    }

    public async Task<TimeLogListResponse> GetTimeLogByProjectIdAsync(int projectId)
    {
        var items = await _db.TimeLogs
            .Include(x => x.Task)
            .Include(x => x.User)
            .Where(x => !x.IsDelete && x.Task.ProjectId == projectId)
            .Select(x => new TimeLogDto
            {
                Id = x.Id,
                TaskId = x.TaskId,
                TaskTitle = x.Task.Title,
                UserId = x.UserId,
                UserName = x.User.Username,
                LogDate = x.LogDate,
                HoursWorked = x.HoursWorked,
                Description = x.Description
            })
            .ToListAsync();

        return new TimeLogListResponse
        {
            Success = true,
            Message = "Success",
            Data = items
        };
    }
}
