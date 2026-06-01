namespace DBADeploymentAPI.Models
{
    public class ApproveDeploymentRequest
    {
        public int DeploymentId { get; set; }
        public int ApprovedBy { get; set; }
        public string? Remarks { get; set; }
    }
}
