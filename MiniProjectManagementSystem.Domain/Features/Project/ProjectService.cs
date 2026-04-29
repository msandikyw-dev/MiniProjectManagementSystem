using Microsoft.EntityFrameworkCore;
using MiniProjectManagementSystem.Database.Entities;
using static MiniProjectManagementSystem.Domain.Features.Project.ProjectModels;

namespace MiniProjectManagementSystem.Domain.Features.Project;

public class ProjectService : IProjectService
{
    private readonly MiniProjectManagementDbContext _db;

    public ProjectService(MiniProjectManagementDbContext db)
    {
        _db = db;
    }

    public async Task<CreateProjectResponse> CreateProjectAsync(CreateProjectRequest request)
    {
        var item = new Database.Entities.Project
        {
            Name = request.Name,
            Description = request.Description,
            CreatedUserId = request.CreatedUserId,
            IsArchived = false,
            CreatedAt = DateTime.Now
        };

        _db.Projects.Add(item);
        await _db.SaveChangesAsync();

        return new CreateProjectResponse
        {
            Success = true,
            Message = "Project created successfully.",
            Data = new ProjectDto
            {
                Id = item.Id,
                Name = item.Name,
                Description = item.Description,
                CreatedUserId = item.CreatedUserId,
                IsArchived = item.IsArchived ?? false
            }
        };
    }

    public async Task<UpdateProjectResponse> UpdateProjectAsync(UpdateProjectRequest request)
    {
        var item = await _db.Projects
            .FirstOrDefaultAsync(x => x.Id == request.Id);

        if (item == null)
        {
            return new UpdateProjectResponse
            {
                Success = false,
                Message = "Project not found."
            };
        }

        item.Name = request.Name;
        item.Description = request.Description;
        item.IsArchived = request.IsArchived;
        item.UpdatedAt = DateTime.Now;

        await _db.SaveChangesAsync();

        return new UpdateProjectResponse
        {
            Success = true,
            Message = "Project updated successfully.",
            Data = new ProjectDto
            {
                Id = item.Id,
                Name = item.Name,
                Description = item.Description,
                CreatedUserId = item.CreatedUserId,
                IsArchived = item.IsArchived ?? false
            }
        };
    }

    public async Task<DeleteProjectResponse> DeleteProjectAsync(DeleteProjectRequest request)
    {
        var item = await _db.Projects
            .FirstOrDefaultAsync(x => x.Id == request.Id);

        if (item == null)
        {
            return new DeleteProjectResponse
            {
                Success = false,
                Message = "Project not found."
            };
        }

        item.IsDelete = true;
        item.UpdatedAt = DateTime.Now;

        await _db.SaveChangesAsync();

        return new DeleteProjectResponse
        {
            Success = true,
            Message = "Project deleted successfully."
        };
    }

    public async Task<ProjectListResponse> ProjectListAsync()
    {
        var items = await _db.Projects
            .Include(x => x.CreatedUser)
            .Where(x => !x.IsDelete)
            .Select(x => new ProjectDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                CreatedUserId = x.CreatedUserId,
                CreatedUserName = x.CreatedUser.Username,
                IsArchived = x.IsArchived ?? false
            })
            .ToListAsync();

        return new ProjectListResponse
        {
            Success = true,
            Message = "Success",
            Data = items
        };
    }
}
