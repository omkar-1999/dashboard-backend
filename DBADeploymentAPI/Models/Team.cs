using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DBADeploymentAPI.Models
{
    [Table("tb_teams")]
    public class Team
    {
        [Key]
        [Column("team_id")]
        public int TeamId { get; set; }

        [Column("team_name")]
        public string? TeamName { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }
    }
}
