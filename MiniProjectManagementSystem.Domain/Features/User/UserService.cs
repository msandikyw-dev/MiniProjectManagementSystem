using Microsoft.EntityFrameworkCore;
using MiniProjectManagementSystem.Database.Entities;
using static MiniProjectManagementSystem.Domain.Features.User.UserModels;

namespace MiniProjectManagementSystem.Domain.Features.User;

public class UserService : IUserService
{
    private readonly MiniProjectManagementDbContext _db;

    public UserService(MiniProjectManagementDbContext db)
    {
        _db = db;
    }

    public async Task<CreateUserResponse> CreateUserAsync(CreateUserRequest request)
    {
        var item = new Database.Entities.User
        {
            Username = request.Username,
            Email = request.Email,
            PasswordHash = request.Password, // Note: In a real app, hash this password
            FullName = request.FullName,
            RoleId = request.RoleId,
            IsActive = true,
            CreatedAt = DateTime.Now
        };

        _db.Users.Add(item);
        await _db.SaveChangesAsync();

        return new CreateUserResponse
        {
            Success = true,
            Message = "User created successfully.",
            Data = new UserDto
            {
                Id = item.Id,
                Username = item.Username,
                Email = item.Email,
                FullName = item.FullName,
                RoleId = item.RoleId,
                IsActive = item.IsActive ?? true
            }
        };
    }

    public async Task<UpdateUserResponse> UpdateUserAsync(UpdateUserRequest request)
    {
        var item = await _db.Users
            .FirstOrDefaultAsync(x => x.Id == request.Id);

        if (item == null)
        {
            return new UpdateUserResponse
            {
                Success = false,
                Message = "User not found."
            };
        }

        item.Username = request.Username;
        item.Email = request.Email;
        item.FullName = request.FullName;
        item.RoleId = request.RoleId;
        item.IsActive = request.IsActive;
        item.UpdatedAt = DateTime.Now;

        await _db.SaveChangesAsync();

        return new UpdateUserResponse
        {
            Success = true,
            Message = "User updated successfully.",
            Data = new UserDto
            {
                Id = item.Id,
                Username = item.Username,
                Email = item.Email,
                FullName = item.FullName,
                RoleId = item.RoleId,
                IsActive = item.IsActive ?? true
            }
        };
    }

    public async Task<DeleteUserResponse> DeleteUserAsync(DeleteUserRequest request)
    {
        var item = await _db.Users
            .FirstOrDefaultAsync(x => x.Id == request.Id);

        if (item == null)
        {
            return new DeleteUserResponse
            {
                Success = false,
                Message = "User not found."
            };
        }

        item.IsDelete = true; // Using Soft Delete
        item.UpdatedAt = DateTime.Now;
        
        await _db.SaveChangesAsync();

        return new DeleteUserResponse
        {
            Success = true,
            Message = "User deleted successfully."
        };
    }

    public async Task<UserListResponse> UserListAsync()
    {
        var items = await _db.Users
            .Include(x => x.Role)
            .Where(x => !x.IsDelete)
            .Select(x => new UserDto
            {
                Id = x.Id,
                Username = x.Username,
                Email = x.Email,
                FullName = x.FullName,
                RoleId = x.RoleId,
                RoleName = x.Role.Name,
                IsActive = x.IsActive ?? true
            })
            .ToListAsync();

        return new UserListResponse
        {
            Success = true,
            Message = "Success",
            Data = items
        };
    }
}
