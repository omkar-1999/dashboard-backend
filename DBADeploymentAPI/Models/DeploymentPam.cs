namespace DBADeploymentAPI.Models
{
    public class AddPamRequest
    {
        public int deployment_id { get; set; }
        public string? pam_id { get; set; }
        public int user_id { get; set; }
    }
}
