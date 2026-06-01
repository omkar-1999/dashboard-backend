namespace DBADeploymentAPI.Models
{
    public class WorkflowAction
    {
        public int DeploymentId { get; set; }

        public required string ActionName { get; set; }

        public required string CurrentStep { get; set; }

        public required string NextStep { get; set; }

        public required string Role { get; set; }
    }
}