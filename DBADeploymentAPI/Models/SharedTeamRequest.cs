namespace DBADeploymentAPI.Models
{
    public class SharedTeamRequest
    {
        public int deployment_id { get; set; }
        public int team_id { get; set; }

        public int shared_by { get; set; }
    }
}