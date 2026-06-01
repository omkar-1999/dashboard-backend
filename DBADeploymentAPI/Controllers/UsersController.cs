using DBADeploymentAPI.Data;
using DBADeploymentAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DBADeploymentAPI.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _context;

    public UsersController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        var users = await _context.Users
            .Where(x => x.IsActive)
            .Select(x => new
            {
                id = x.UserId,
                name = x.DisplayName ?? x.UserName
            })
            
            .ToListAsync();

        return Ok(users);
    }

    [HttpGet("active")]
    public async Task<IActionResult> GetActiveUsers()
    {
        var users = await _context.Users
            .Where(x => x.IsActive)
            .Select(x => new { x.UserId, x.UserName })
            .ToListAsync();

        return Ok(users);
    }

    [HttpGet("approvers")]
    public async Task<IActionResult> GetApprovers()
    {
        var users = await _context.Users
            .Where(x => x.IsActive && x.IsApprover)
            .Select(x => new
            {
                userId = x.UserId,
                displayName = x.DisplayName ?? x.UserName,
                email = x.Email
            })
            .ToListAsync();

        return Ok(users);
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser(User user)
    {
        user.CreatedAt = DateTime.Now;

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return Ok(user);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUser(int id, User user)
    {
        var existing = await _context.Users.FindAsync(id);

        if (existing == null)
            return NotFound();

        existing.DisplayName = user.DisplayName;
        existing.Email = user.Email;
        existing.RoleName = user.RoleName;
        existing.IsActive = user.IsActive;

        await _context.SaveChangesAsync();

        return Ok(existing);
    }
}