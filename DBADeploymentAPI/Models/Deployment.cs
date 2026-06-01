using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DBADeploymentAPI.Models
{
    [Table("tb_deployments")]
    public class Deployment
    {
        [Key]
        public int deployment_id { get; set; }

        public required string deployment_code { get; set; }

        public int? database_id { get; set; }

        public required string database_name { get; set; }

        public required string requested_by { get; set; }

        public required string deployment_url { get; set; }

        public required string change_request { get; set; }

        public required string pr_number { get; set; }

        public required string pr_approval_url { get; set; }

        public required string reason { get; set; }

        public required string status { get; set; }

        public bool is_locked { get; set; }

        public DateTime created_at { get; set; }

        public DateTime? updated_at { get; set; }

        public int? status_id { get; set; }

        public DateTime created_date { get; set; }

        public DateTime? closed_date { get; set; }

        public required string updated_by { get; set; }
        public DateTime RequestedDate { get; internal set; }
        public int Id { get; internal set; }
    }
}