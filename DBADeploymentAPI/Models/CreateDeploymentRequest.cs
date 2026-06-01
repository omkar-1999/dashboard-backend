
namespace DBADeploymentAPI.Models;
public class CreateDeploymentRequest
{
    public string DeploymentCode { get; set; } = string.Empty;
    public int DatabaseId { get; set; }
    public int RequestedBy { get; set; }
    public string Reason { get; set; } = string.Empty;

    public string? DeploymentUrl { get; set; }
    public string? ChangeRequest { get; set; }
    public string? PrNumber { get; set; }
    public string? PrApprovalUrl { get; set; }

    public string? SqlScript { get; set; }
    public string? Remarks { get; set; }
    public DateTime? ScheduleAt { get; set; }


    public List<int>? SharedUsers { get; set; }

    public List<int>? SharedTeams { get; set; }
    public List<IFormFile>? Files { get; set; }

    public List<IFormFile>? Screenshots { get; set; }
}
