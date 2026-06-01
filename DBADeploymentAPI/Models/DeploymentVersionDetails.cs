namespace DBADeploymentAPI.Models
{
    public class DeploymentVersionDetails
    {
        public int deployment_id { get; set; }

        public int version_number { get; set; }

        // Database
        public int? database_id { get; set; }

        public string database_name { get; set; } = "";

        // User
        public int? user_id { get; set; }

        public string user_name { get; set; } = "";

        public string display_name { get; set; } = "";

        public string email { get; set; } = "";

        // Version Details
        public string reason { get; set; } = "";

        public string deploymentUrl { get; set; } = "";

        public string prNumber { get; set; } = "";

        public string changeRequest { get; set; } = "";

        public string prApprovalUrl { get; set; } = "";

        public string remarks { get; set; } = "";

        public string sqlScript { get; set; } = "";

        public DateTime? amended_at { get; set; }
    }
}
