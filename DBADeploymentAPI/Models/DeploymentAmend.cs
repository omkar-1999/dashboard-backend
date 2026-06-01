namespace DBADeploymentAPI.Models
{
    public class AmendDeploymentRequest
    {
        public int DeploymentId { get; set; }

        public int UserId { get; set; }

        public string? Reason { get; set; }

        public string? SqlScript { get; set; }

        public string? Remarks { get; set; }

        public string? DeploymentUrl { get; set; }

        public string? ChangeRequest { get; set; }

        public string? PrNumber { get; set; }

        public string? PrApprovalUrl { get; set; }

        public List<IFormFile>? Files { get; set; }

        public List<IFormFile>? Screenshots { get; set; }
    }
}