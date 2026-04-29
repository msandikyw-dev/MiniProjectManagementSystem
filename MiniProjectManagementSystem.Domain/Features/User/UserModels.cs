using MiniProjectManagementSystem.Shared;

namespace MiniProjectManagementSystem.Domain.Features.User;

public class UserModels
{
    public class UserDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? FullName { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }

    public class CreateUserRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? FullName { get; set; }
        public int RoleId { get; set; }
    }

    public class CreateUserResponse : BaseResponse<UserDto> { }

    public class UpdateUserRequest
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? FullName { get; set; }
        public int RoleId { get; set; }
        public bool IsActive { get; set; }
    }

    public class UpdateUserResponse : BaseResponse<UserDto> { }

    public class DeleteUserRequest
    {
        public int Id { get; set; }
    }

    public class DeleteUserResponse : BaseResponse { }

    public class UserListResponse : BaseResponse<List<UserDto>> { }
}
