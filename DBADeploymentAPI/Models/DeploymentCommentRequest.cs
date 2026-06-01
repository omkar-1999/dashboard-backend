namespace DBADeploymentAPI.Models
{
    using Microsoft.AspNetCore.Http;

    public class AddCommentRequest
    {
        public int DeploymentId { get; set; }
        public string? CommentText { get; set; }
        public int UserId { get; set; }

        public int VersionNumber { get; set; }


        public string? Remarks { get; set; }

        public List<IFormFile>? Attachments { get; set; }
        public List<IFormFile>? Screenshots { get; set; }
    }
}
