using Microsoft.EntityFrameworkCore;
using MiniProjectManagementSystem.Database.Entities;
using static MiniProjectManagementSystem.Domain.Features.Task.TaskModels;

namespace MiniProjectManagementSystem.Domain.Features.Task;

public class TaskService : ITaskService
{
    private readonly MiniProjectManagementDbContext _db;

    public TaskService(MiniProjectManagementDbContext db)
    {
        _db = db;
    }

    public async Task<CreateTaskResponse> CreateTaskAsync(CreateTaskRequest request)
    {
        var item = new Database.Entities.Task
        {
            ProjectId = request.ProjectId,
            Title = request.Title,
            Description = request.Description,
            Status = request.Status,
            Priority = request.Priority,
            DueDate = request.DueDate,
            CreatedUserId = request.CreatedUserId,
            CreatedAt = DateTime.Now
        };

        _db.Tasks.Add(item);
        await _db.SaveChangesAsync();

        return new CreateTaskResponse
        {
            Success = true,
            Message = "Task created successfully.",
            Data = new TaskDto
            {
                Id = item.Id,
                ProjectId = item.ProjectId,
                Title = item.Title,
                Description = item.Description,
                Status = item.Status,
                Priority = item.Priority,
                DueDate = item.DueDate,
                CreatedUserId = item.CreatedUserId
            }
        };
    }

    public async Task<UpdateTaskResponse> UpdateTaskAsync(UpdateTaskRequest request)
    {
        var item = await _db.Tasks
            .FirstOrDefaultAsync(x => x.Id == request.Id);

        if (item == null)
        {
            return new UpdateTaskResponse
            {
                Success = false,
                Message = "Task not found."
            };
        }

        item.Title = request.Title;
        item.Description = request.Description;
        item.Status = request.Status;
        item.Priority = request.Priority;
        item.DueDate = request.DueDate;
        item.UpdatedAt = DateTime.Now;

        await _db.SaveChangesAsync();

        return new UpdateTaskResponse
        {
            Success = true,
            Message = "Task updated successfully.",
            Data = new TaskDto
            {
                Id = item.Id,
                ProjectId = item.ProjectId,
                Title = item.Title,
                Description = item.Description,
                Status = item.Status,
                Priority = item.Priority,
                DueDate = item.DueDate,
                CreatedUserId = item.CreatedUserId
            }
        };
    }

    public async Task<DeleteTaskResponse> DeleteTaskAsync(DeleteTaskRequest request)
    {
        var item = await _db.Tasks
            .FirstOrDefaultAsync(x => x.Id == request.Id);

        if (item == null)
        {
            return new DeleteTaskResponse
            {
                Success = false,
                Message = "Task not found."
            };
        }

        item.IsDelete = true;
        item.UpdatedAt = DateTime.Now;

        await _db.SaveChangesAsync();

        return new DeleteTaskResponse
        {
            Success = true,
            Message = "Task deleted successfully."
        };
    }

    public async Task<TaskListResponse> TaskListAsync(int? projectId = null)
    {
        var query = _db.Tasks
            .Include(x => x.Project)
            .Include(x => x.CreatedUser)
            .Where(x => !x.IsDelete);

        if (projectId.HasValue)
        {
            query = query.Where(x => x.ProjectId == projectId.Value);
        }

        var items = await query
            .Select(x => new TaskDto
            {
                Id = x.Id,
                ProjectId = x.ProjectId,
                ProjectName = x.Project.Name,
                Title = x.Title,
                Description = x.Description,
                Status = x.Status,
                Priority = x.Priority,
                DueDate = x.DueDate,
                CreatedUserId = x.CreatedUserId,
                CreatedUserName = x.CreatedUser.Username
            })
            .ToListAsync();

        return new TaskListResponse
        {
            Success = true,
            Message = "Success",
            Data = items
        };
    }
}
