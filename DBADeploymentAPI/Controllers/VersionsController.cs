using DBADeploymentAPI.Data;
using DBADeploymentAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
[ApiController]
[Route("api/versions")]
public class VersionsController : ControllerBase
{
    private readonly AppDbContext _context;

    public VersionsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("{deploymentId}")]
    public async Task<IActionResult> GetVersions(int deploymentId)
    {
        var versions = await _context.DeploymentVersions
            .Where(v => v.DeploymentId == deploymentId)
            .ToListAsync();

        return Ok(versions);
    }

    [HttpPost]
    public async Task<IActionResult> CreateVersion(DeploymentVersion version)
    {
        _context.DeploymentVersions.Add(version);

        await _context.SaveChangesAsync();

        return Ok(version);
    }
}