namespace DBADeploymentAPI.Models
{
    public class SharedUserRequest
    {
        public int deployment_id { get; set; }
        public int user_id { get; set; }
        public int shared_by { get; set; }
    }
}