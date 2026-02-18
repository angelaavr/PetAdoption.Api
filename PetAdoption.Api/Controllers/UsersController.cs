using Microsoft.AspNetCore.Mvc;
using PetAdoption.Api.Entities;
using PetAdoption.Api.Services;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] User user)
    {
        var created = await _userService.CreateUserAsync(user);
        return CreatedAtAction(nameof(GetAllUsers), new { id = created.Id }, created);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllUsers()
    {
        var users = await _userService.GetAllUsersAsync();
        return Ok(users);
    }
}
