using static MiniProjectManagementSystem.Domain.Features.User.UserModels;

namespace MiniProjectManagementSystem.Domain.Features.User;

public interface IUserService
{
    Task<CreateUserResponse> CreateUserAsync(CreateUserRequest request);
    Task<UpdateUserResponse> UpdateUserAsync(UpdateUserRequest request);
    Task<DeleteUserResponse> DeleteUserAsync(DeleteUserRequest request);
    Task<UserListResponse> UserListAsync();
}
