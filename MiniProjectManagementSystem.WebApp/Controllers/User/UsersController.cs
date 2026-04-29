using Microsoft.AspNetCore.Mvc;
using MiniProjectManagementSystem.Domain.Features.User;
using static MiniProjectManagementSystem.Domain.Features.User.UserModels;

namespace MiniProjectManagementSystem.WebApp.Controllers.User;

public class UsersController : Controller
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    public async Task<IActionResult> Index()
    {
        var result = await _userService.UserListAsync();
        return View(result);
    }

    public IActionResult Create()
    {
        return View(new CreateUserRequest());
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateUserRequest request)
    {
        var result = await _userService.CreateUserAsync(request);
        if (result.Success)
        {
            return RedirectToAction(nameof(Index));
        }
        ModelState.AddModelError("", result.Message);
        return View(request);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var users = await _userService.UserListAsync();
        var user = users.Data?.FirstOrDefault(u => u.Id == id);
        if (user == null) return NotFound();

        var request = new UpdateUserRequest
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            FullName = user.FullName,
            RoleId = user.RoleId,
            IsActive = user.IsActive
        };
        return View(request);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(UpdateUserRequest request)
    {
        var result = await _userService.UpdateUserAsync(request);
        if (result.Success)
        {
            return RedirectToAction(nameof(Index));
        }
        ModelState.AddModelError("", result.Message);
        return View(request);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _userService.DeleteUserAsync(new DeleteUserRequest { Id = id });
        return RedirectToAction(nameof(Index));
    }
}
