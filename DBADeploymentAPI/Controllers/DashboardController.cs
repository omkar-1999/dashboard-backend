using DBADeploymentAPI.Data;
using DBADeploymentAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/dashboard")]
#pragma warning disable CA1050 // Declare types in namespaces
public class DashboardController : ControllerBase
#pragma warning restore CA1050 // Declare types in namespaces
{
    private readonly AppDbContext _context;
    private readonly DeploymentService _service;

    public DashboardController(
        AppDbContext context,
        DeploymentService service)
    {
        _context = context;
        _service = service;
    }

    [HttpGet("deployments")]
    public async Task<IActionResult> GetDeployments()
    {
        var deployments = await _context.VwDeploymentFullDetails
            .OrderByDescending(x => x.deployment_code)
            .Select(x => new
            {
                x.deployment_id,
                x.deployment_code,
                x.database_name,
                x.requested_by,
                x.reason,
                x.status_name,
                created_date = x.created_date.ToString("dd MMM yyyy HH:mm"),
                x.is_locked,
                x.deployment_url,
                x.change_request,
                x.pr_number,
                x.pr_approval_url,
                x.ScheduleAt,
                x.SqlScript,
                x.Remarks,

                x.pam_ids,
                x.shared_users,
                x.shared_teams,
                x.version_number
            })
            .ToListAsync();

        return Ok(deployments);
    }

    [HttpGet("latest-deployment/{deploymentId}")]
    public async Task<IActionResult> GetLatestDeployment(int deploymentId)
    {
        var deployment = await _context.VwDeploymentFullDetails
            .Where(x => x.deployment_id == deploymentId)
            .Select(x => new
            {
                x.deployment_id,
                x.deployment_code,
                x.version_number,

                x.database_name,
                x.requested_by,

                x.reason,
                x.status_name,

                x.deployment_url,
                x.change_request,
                x.pr_number,
                x.pr_approval_url,

                x.SqlScript,
                x.Remarks,

                x.shared_users,
                x.shared_teams,

                x.created_date
            })
            .FirstOrDefaultAsync();

        if (deployment == null)
        {
            return NotFound(new
            {
                message = "Deployment not found"
            });
        }

        return Ok(deployment);
    }

    [HttpGet("version-details/{deploymentId}/{versionNumber}")]
    public async Task<IActionResult> GetDeploymentVersionDetails(
        int deploymentId,
        int versionNumber)
    {
        var data =
            await _service.GetDeploymentVersionDetails(
                deploymentId,
                versionNumber
            );

        if (data == null)
        {
            return NotFound(new
            {
                message = "Version details not found"
            });
        }

        return Ok(data);
    }

    [HttpGet("auditscomments/{deploymentId}")]
    public async Task<IActionResult> GetDeploymentAuditsComments(int deploymentId)
    {
        var data = await _context.VwDeploymentAuditsComments
            .Where(x => x.deployment_id == deploymentId)
            .OrderByDescending(x => x.activity_time)
            .Select(x => new
            {
                x.deployment_id,
                x.version_number,
                x.SqlScript,
                x.database_name,
                activity_type = x.activity_type ?? "",
                comment_text = x.comment_text ?? "",
                remarks = x.remarks ?? "",
                attachment = x.attachment ?? "",
                screenshots = x.screenshots ?? "",
                user_name = x.user_name ?? "",
                activity_time = x.activity_time.HasValue
                    ? x.activity_time.Value.ToString("dd MMM yyyy HH:mm")
                    : ""
            })
            .ToListAsync();

        return Ok(data);
    }

    [HttpGet("auditscomments/{deploymentCode}/{*filePath}")]
    public IActionResult GetAuditFile(
    string deploymentCode,
    string filePath)
    {
        var fullPath = Path.Combine(
            @"\\sinsql25uat\D$\ImplementationLogs",
            deploymentCode,
            filePath
        );

        if (!System.IO.File.Exists(fullPath))
            return NotFound();

        var contentType = "application/octet-stream";

        var ext = Path.GetExtension(fullPath).ToLower();

        if (ext == ".png")
            contentType = "image/png";
        else if (ext == ".jpg" || ext == ".jpeg")
            contentType = "image/jpeg";

        return PhysicalFile(fullPath, contentType);
    }
}
