using DBADeploymentAPI.Data;
using DBADeploymentAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;


[Authorize]
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;

    public AuthController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUser()
    {
        var windowsUser = User.Identity?.Name;

        if (windowsUser == null)
            return Unauthorized();

        var username = windowsUser.Split('\\').Last();

        var user = await _context.Users
            .Where(x => x.UserName == username)
            .Select(x => new
            {
                x.UserId,
                x.UserName,
                x.DisplayName,
                x.RoleName
            })
            .FirstOrDefaultAsync();

        if (user == null)
            return Unauthorized("User not found");

        return Ok(user);
    }
}