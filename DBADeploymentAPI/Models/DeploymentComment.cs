namespace DBADeploymentAPI.Models
{
    public class DeploymentComment
    {
        public int Id { get; set; }

        public int DeploymentId { get; set; }

        public int? VersionNumber { get; set; }
        public string? CommentText { get; set; }
        public int UserId { get; set; }
        public DateTime CommentDate { get; set; }

        public string? Remarks { get; set; }
        public string? Attachment { get; set; }
        public string? Screenshots { get; set; }
    }
}