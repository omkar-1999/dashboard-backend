namespace DBADeploymentAPI.Models
{
    public class DeploymentSharedUser
    {
        public int Id { get; set; }

        public int DeploymentId { get; set; }

        public required string UserName { get; set; }
    }
}