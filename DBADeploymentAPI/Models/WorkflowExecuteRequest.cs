namespace DBADeploymentAPI.Models
{
    public class WorkflowExecuteRequest
    {
        public int DeploymentId { get; set; }

        public required string ActionName { get; set; }
    }
}