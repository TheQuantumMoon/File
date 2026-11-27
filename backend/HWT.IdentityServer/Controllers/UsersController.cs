using Duende.IdentityServer;
using HWT.IdentityServer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/users")]
[Authorize(AuthenticationSchemes = IdentityServerConstants.LocalApi.AuthenticationScheme, Roles = "Admin")]
public class UsersController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;

    public UsersController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    [HttpGet]
public async Task<IActionResult> GetUsers(
    [FromQuery] string? name,
    [FromQuery] string? email,
    [FromQuery] string? role)
{
    var users = _userManager.Users.AsQueryable();

    if (!string.IsNullOrWhiteSpace(name))
    {
        var nameFilter = name.Trim().ToLower();
        users = users.Where(user =>
            user.UserName != null &&
            user.UserName.ToLower().Contains(nameFilter));
    }

    if (!string.IsNullOrWhiteSpace(email))
    {
        var emailFilter = email.Trim().ToLower();
        users = users.Where(user =>
            user.Email != null &&
            user.Email.ToLower().Contains(emailFilter));
    }

    var matchingUsers = await users
        .OrderBy(user => user.UserName)
        .ToListAsync();

    if (!string.IsNullOrWhiteSpace(role))
    {
        var roleFilter = role.Trim();
        var usersInRole = await _userManager.GetUsersInRoleAsync(roleFilter);
        var usersInRoleIds = usersInRole
            .Select(user => user.Id)
            .ToHashSet();

        matchingUsers = matchingUsers
            .Where(user => usersInRoleIds.Contains(user.Id))
            .ToList();
    }

    var result = new List<object>();

    foreach (var user in matchingUsers)
    {
        result.Add(new
        {
            user.Id,
            user.UserName,
            user.Email,
            Roles = await _userManager.GetRolesAsync(user)
        });
    }

    return Ok(result);
}

    [HttpPost]
    public async Task<IActionResult> Create(CreateUserRequest request)
    {
        var user = new ApplicationUser
        {
            UserName = request.Name,
            Email = request.Email
        };

        var result = await _userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
            return BadRequest(result.Errors);

        if (request.Role?.Length > 0)
        {
            var roleResult = await _userManager.AddToRolesAsync(user, [request.Role]);

            if (!roleResult.Succeeded)
                return BadRequest(roleResult.Errors);
        }

        return Created($"/api/users/{user.Id}", new {user.UserName ,user.Id, user.Email });
    }

    [HttpDelete]
public async Task<IActionResult> DeleteByEmail([FromQuery] string email)
{
    if (string.IsNullOrWhiteSpace(email))
        return BadRequest(new { message = "Email is required." });

    var user = await _userManager.FindByEmailAsync(email.Trim());

    if (user is null)
        return NotFound(new { message = "No user found with that email address." });

    var result = await _userManager.DeleteAsync(user);

    if (!result.Succeeded)
        return BadRequest(result.Errors);

    return NoContent();
}
}

public record CreateUserRequest(string Name,string Email, string Password, string? Role);