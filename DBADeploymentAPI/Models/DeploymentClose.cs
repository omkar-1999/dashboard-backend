namespace DBADeploymentAPI.Models
{
    public class CloseRequest
    {
        public int DeploymentId { get; set; }
        public string? StatusId { get; set; }
        public int UserId { get; set; }
    }
}
