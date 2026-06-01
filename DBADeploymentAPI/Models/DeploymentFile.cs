namespace DBADeploymentAPI.Models
{
    public class DeploymentFile
    {
        public int Id { get; set; }

        public int VersionId { get; set; }

        public string? FileName { get; set; }

        public string? FilePath { get; set; }

        public required DeploymentVersion Version { get; set; }
    }
}