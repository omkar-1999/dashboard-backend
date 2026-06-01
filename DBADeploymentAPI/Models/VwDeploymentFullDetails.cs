public class VwDeploymentFullDetails
{
    public int deployment_id { get; set; }
    public required string deployment_code { get; set; }
    public required string database_name { get; set; }
    public required string requested_by { get; set; }
    public required string reason { get; set; }
    public required string status_name { get; set; }
    public DateTime created_date { get; set; }
    public bool is_locked { get; set; }

    public string? deployment_url { get; set; }

    public string? change_request { get; set; }
    public string? pr_number { get; set; }
    public string? pr_approval_url { get; set; }

    public string? SqlScript { get; set; }
    public string? Remarks { get; set; }

    public string? pam_ids { get; set; }

    public string? shared_users { get; set; }

    public string? shared_teams { get; set; }

    public int? version_number { get; set; }

    public DateTime? ScheduleAt { get; set; }
}