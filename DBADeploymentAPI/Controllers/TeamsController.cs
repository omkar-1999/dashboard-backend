using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DBADeploymentAPI.Data;
using DBADeploymentAPI.Models;

namespace DBADeploymentAPI.Controllers;

[ApiController]
[Route("api/teams")]
public class TeamsController : ControllerBase
{
    private readonly AppDbContext _context;

    public TeamsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetTeams()
    {
        var teams = await _context.Teams
            .Select(x => new
            {
                x.TeamId,
                x.TeamName
            })
            .OrderBy(x => x.TeamId)
            .ToListAsync();

        return Ok(teams);
    }

    [HttpGet("{id}/users")]
    public async Task<IActionResult> GetTeamUsers(int id)
    {
        var users = await _context.Users
            .Select(x => new
            {
                x.UserId,
                x.UserName
            })
            .ToListAsync();

        return Ok(users);
    }

    [HttpPost]
    public async Task<IActionResult> CreateTeam(Team team)
    {
        team.CreatedAt = DateTime.Now;

        _context.Teams.Add(team);
        await _context.SaveChangesAsync();

        return Ok(team);
    }
}