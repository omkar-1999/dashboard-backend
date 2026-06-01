namespace DBADeploymentAPI.Models
{
    public class LockRequest
    {
        public int DeploymentId { get; set; }
        public int StatusId { get; set; }
        public int UserId { get; set; }
    }
}
