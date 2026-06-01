namespace DBADeploymentAPI.Models
{
    public class DashboardDeployment
    {
        public int DeploymentId { get; set; }

        public required string DatabaseName { get; set; }

        public required string RequestedBy { get; set; }

        public required string Status { get; set; }

        public DateTime RequestedDate { get; set; }

        public required string CurrentStep { get; set; }

        public string? pam_ids { get; set; }
    }
}