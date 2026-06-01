using DBADeploymentAPI.Data;
using DBADeploymentAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
[ApiController]
[Route("api/comments")]
public class CommentsController : ControllerBase
{
    private readonly AppDbContext _context;

    public CommentsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("{deploymentId}")]
    public async Task<IActionResult> GetComments(int deploymentId)
    {
        return Ok(await _context.DeploymentComments
            .Where(c => c.DeploymentId == deploymentId)
            .ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> AddComment(DeploymentComment comment)
    {
        comment.CommentDate = DateTime.Now;

        _context.DeploymentComments.Add(comment);

        await _context.SaveChangesAsync();

        return Ok(comment);
    }

   
}