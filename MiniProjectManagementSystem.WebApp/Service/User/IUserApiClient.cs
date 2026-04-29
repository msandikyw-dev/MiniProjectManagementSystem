using MiniProjectManagementSystem.Shared;
using Refit;
using static MiniProjectManagementSystem.Domain.Features.User.UserModels;

namespace MiniProjectManagementSystem.WebApp.Service.User;

public interface IUserApiClient
{
    [Get("/api/users")]
    Task<UserListResponse> GetUsersAsync();

    [Post("/api/users")]
    Task<CreateUserResponse> CreateUserAsync([Body] CreateUserRequest request);

    [Put("/api/users/{id}")]
    Task<UpdateUserResponse> UpdateUserAsync(int id, [Body] UpdateUserRequest request);

    [Delete("/api/users/{id}")]
    Task<DeleteUserResponse> DeleteUserAsync(int id);
}
