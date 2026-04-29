using Microsoft.AspNetCore.Mvc;
using MiniProjectManagementSystem.Domain.Features.User;
using static MiniProjectManagementSystem.Domain.Features.User.UserModels;

namespace MiniProjectManagementSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        var result = await _userService.UserListAsync();
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request)
    {
        var result = await _userService.CreateUserAsync(request);
        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserRequest request)
    {
        if (id != request.Id)
        {
            return BadRequest("ID mismatch");
        }
        var result = await _userService.UpdateUserAsync(request);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var result = await _userService.DeleteUserAsync(new DeleteUserRequest { Id = id });
        return Ok(result);
    }
}
