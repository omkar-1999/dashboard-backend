namespace DBADeploymentAPI.Models
{
    public class DeploymentVersion
    {
        public int Id { get; set; }

        public int DeploymentId { get; set; }

        public required string VersionNumber { get; set; }

        public required string Description { get; set; }

        public required Deployment Deployment { get; set; }

        public ICollection<DeploymentFile>? Files { get; set; }
    }
}