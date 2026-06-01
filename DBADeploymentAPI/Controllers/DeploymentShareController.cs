using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using DBADeploymentAPI.Data;
using DBADeploymentAPI.Models;

namespace DBADeploymentAPI.Controllers
{
    [ApiController]
    [Route("api/deployments/share")]
    public class DeploymentShareController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DeploymentShareController(AppDbContext context)
        {
            _context = context;
        }

        // SHARE USER
        [HttpPost("user")]
        public async Task<IActionResult> ShareUser([FromBody] SharedUserRequest req)
        {
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC sp_share_deployment_user @deployment_id, @user_id, @shared_by",
                new SqlParameter("@deployment_id", req.deployment_id),
                new SqlParameter("@user_id", req.user_id),
                new SqlParameter("@shared_by", req.shared_by)
            );

            return Ok();
        }

        // SHARE TEAM
        [HttpPost("team")]
        public async Task<IActionResult> ShareTeam([FromBody] SharedTeamRequest req)
        {
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC sp_share_deployment_team @deployment_id, @team_id, @shared_by ",
                new SqlParameter("@deployment_id", req.deployment_id),
                new SqlParameter("@team_id", req.team_id),
                new SqlParameter("@shared_by", req.shared_by)
            );

            return Ok();
        }
    }
} 