namespace DBADeploymentAPI.Models
{
    public class RequestApprovalDto
    {
        public int Deployment_Id { get; set; }
        public int Approver_Id { get; set; }
        public int Requested_By { get; set; }
    }
}
