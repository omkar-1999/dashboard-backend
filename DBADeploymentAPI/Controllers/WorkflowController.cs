using DBADeploymentAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DBADeploymentAPI.Controllers
{
    [ApiController]
    [Route("api/workflow")]
    public class WorkflowController : ControllerBase
    {
        private readonly AppDbContext _context;

        public WorkflowController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("available-actions/{deploymentId}")]
        public async Task<IActionResult> GetActions(int deploymentId)
        {
            var actions = await _context
                .Set<Models.WorkflowAction>()
                .FromSqlRaw("SELECT * FROM vw_deployment_available_actions WHERE deployment_id = {0}", deploymentId)
                .ToListAsync();

            return Ok(actions);
        }
    
    
        }
    }
