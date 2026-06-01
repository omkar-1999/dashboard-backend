namespace DBADeploymentAPI.Models
{
    public class DatabaseDto
    {
        public int database_id { get; set; }
        public required string database_name { get; set; }
    }
}