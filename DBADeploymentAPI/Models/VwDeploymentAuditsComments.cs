public class VwDeploymentAuditsComments
{
    public int deployment_id { get; set; }
    public string? activity_type { get; set; }
    public string? comment_text { get; set; }
    public string? user_name { get; set; }

    public string? database_name { get; set; }

    public string? requester { get; set; }   

    public string? SqlScript { get; set; }
    public DateTime? activity_time { get; set; }
    public string? source { get; set; }

    public string? remarks { get; set; }

    public string? attachment { get; set; }

    public string? screenshots { get; set; }
    public int? version_number { get; set; }
}