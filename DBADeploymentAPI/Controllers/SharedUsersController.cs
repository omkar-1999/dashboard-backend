using DBADeploymentAPI.Data;
using DBADeploymentAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
[ApiController]
[Route("api/shared-users")]
public class SharedUsersController : ControllerBase
{
    private readonly AppDbContext _context;

    public SharedUsersController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> AddUser(DeploymentSharedUser user)
    {
        _context.DeploymentSharedUsers.Add(user);

        await _context.SaveChangesAsync();

        return Ok(user);
    }

    [HttpGet("{deploymentId}")]
    public async Task<IActionResult> GetUsers(int deploymentId)
    {
        return Ok(await _context.DeploymentSharedUsers
            .Where(u => u.DeploymentId == deploymentId)
            .ToListAsync());
    }
}