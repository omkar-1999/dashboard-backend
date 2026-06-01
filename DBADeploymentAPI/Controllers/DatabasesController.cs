using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DBADeploymentAPI.Data;

namespace DBADeploymentAPI.Controllers
{
    [ApiController]
    [Route("api/databases")]
    public class DatabasesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DatabasesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetDatabases()
        {
            var databases = await _context.Databases.ToListAsync();
            return Ok(databases);
        }
    }
}