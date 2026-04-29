using Microsoft.EntityFrameworkCore;
using MiniProjectManagementSystem.Database.Entities;
using static MiniProjectManagementSystem.Domain.Features.TaskAssignment.TaskAssignmentModels;

namespace MiniProjectManagementSystem.Domain.Features.TaskAssignment;

public class TaskAssignmentService : ITaskAssignmentService
{
    private readonly MiniProjectManagementDbContext _db;

    public TaskAssignmentService(MiniProjectManagementDbContext db)
    {
        _db = db;
    }

    public async Task<CreateTaskAssignmentResponse> CreateTaskAssignmentAsync(CreateTaskAssignmentRequest request)
    {
        var existingUserIds = await _db.TaskAssignments
            .Where(x => x.TaskId == request.TaskId && !x.IsDelete)
            .Select(x => x.UserId)
            .ToListAsync();

        var newUserIds = request.UserIds.Except(existingUserIds).ToList();

        if (!newUserIds.Any())
        {
            return new CreateTaskAssignmentResponse
            {
                Success = true,
                Message = "All users are already assigned or no new users were provided."
            };
        }

        var items = newUserIds.Select(userId => new Database.Entities.TaskAssignment
        {
            TaskId = request.TaskId,
            UserId = userId,
            CreatedAt = DateTime.Now
        }).ToList();

        _db.TaskAssignments.AddRange(items);
        await _db.SaveChangesAsync();

        return new CreateTaskAssignmentResponse
        {
            Success = true,
            Message = $"{items.Count} user(s) assigned successfully."
        };
    }

    public async Task<DeleteTaskAssignmentResponse> DeleteTaskAssignmentAsync(DeleteTaskAssignmentRequest request)
    {
        var item = await _db.TaskAssignments
            .FirstOrDefaultAsync(x => x.Id == request.Id);

        if (item == null)
        {
            return new DeleteTaskAssignmentResponse
            {
                Success = false,
                Message = "Assignment not found."
            };
        }

        item.IsDelete = true;
        item.UpdatedAt = DateTime.Now;

        await _db.SaveChangesAsync();

        return new DeleteTaskAssignmentResponse
        {
            Success = true,
            Message = "Assignment removed successfully."
        };
    }

    public async Task<TaskAssignmentListResponse> TaskAssignmentListAsync(int? taskId = null, int? userId = null)
    {
        var query = _db.TaskAssignments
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
            .Select(x => new TaskAssignmentDto
            {
                Id = x.Id,
                TaskId = x.TaskId,
                TaskTitle = x.Task.Title,
                UserId = x.UserId,
                UserName = x.User.Username,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync();

        return new TaskAssignmentListResponse
        {
            Success = true,
            Message = "Success",
            Data = items
        };
    }
}
