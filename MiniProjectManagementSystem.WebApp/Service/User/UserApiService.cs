using MiniProjectManagementSystem.Domain.Features.User;
using static MiniProjectManagementSystem.Domain.Features.User.UserModels;

namespace MiniProjectManagementSystem.WebApp.Service.User;

public class UserApiService : IUserService
{
    private readonly IUserApiClient _api;

    public UserApiService(IUserApiClient api)
    {
        _api = api;
    }

    public Task<UserListResponse> UserListAsync() => _api.GetUsersAsync();
    public Task<CreateUserResponse> CreateUserAsync(CreateUserRequest request) => _api.CreateUserAsync(request);
    public Task<UpdateUserResponse> UpdateUserAsync(UpdateUserRequest request) => _api.UpdateUserAsync(request.Id, request);
    public Task<DeleteUserResponse> DeleteUserAsync(DeleteUserRequest request) => _api.DeleteUserAsync(request.Id);
}
