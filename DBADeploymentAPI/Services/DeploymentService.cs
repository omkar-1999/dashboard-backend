using System.Data;
using DBADeploymentAPI.Models;
using Microsoft.Data.SqlClient;

namespace DBADeploymentAPI.Services;

public class DeploymentService
{
    private const string DefaultConnectionName = "DefaultConnection";
    private const string UpdateDeploymentStatusProcedure = "sp_update_deployment_status";

    private readonly IConfiguration _config;
    private readonly ILogger<DeploymentService> _logger;

    public DeploymentService(
        IConfiguration config,
        ILogger<DeploymentService> logger)
    {
        _config = config;
        _logger = logger;
    }

    public async Task<(int id, string Code)> CreateDeployment(CreateDeploymentRequest request)
    {
        _logger.LogDebug(
            "Creating deployment for database {DatabaseId}, requested by {RequestedBy}. HasSqlScript: {HasSqlScript}, HasRemarks: {HasRemarks}, ScheduleAt: {ScheduleAt}",
            request.DatabaseId,
            request.RequestedBy,
            !string.IsNullOrWhiteSpace(request.SqlScript),
            !string.IsNullOrWhiteSpace(request.Remarks),
            request.ScheduleAt);

        var deploymentId = 0;
        var deploymentCode = string.Empty;

        await using var con = CreateConnection();
        await con.OpenAsync();

        await using (var cmd = CreateStoredProcedureCommand("sp_create_deployment", con))
        {
            AddValue(cmd, "@database_id", request.DatabaseId);
            AddValue(cmd, "@requested_by", request.RequestedBy);
            AddValue(cmd, "@reason", request.Reason);
            AddValue(cmd, "@deployment_url", request.DeploymentUrl);
            AddValue(cmd, "@change_request", request.ChangeRequest);
            AddValue(cmd, "@pr_number", request.PrNumber);
            AddValue(cmd, "@pr_approval_url", request.PrApprovalUrl);
            AddMaxNVarChar(cmd, "@SqlScript", request.SqlScript, nullIfWhiteSpace: true);
            AddMaxNVarChar(cmd, "@Remarks", request.Remarks, nullIfWhiteSpace: true);
            AddValue(cmd, "@ScheduleAt", request.ScheduleAt);

            await using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                deploymentId = Convert.ToInt32(reader["deployment_id"]);
                deploymentCode = reader["deployment_code"]?.ToString() ?? string.Empty;
            }
        }

        await AddDeploymentFilesAsync(con, deploymentId, request.Files, request.RequestedBy);
        await ShareDeploymentWithUsersAsync(con, deploymentId, request.SharedUsers, request.RequestedBy);
        await ShareDeploymentWithTeamsAsync(con, deploymentId, request.SharedTeams, request.RequestedBy);

        _logger.LogInformation(
            "Created deployment {DeploymentId} with code {DeploymentCode}.",
            deploymentId,
            deploymentCode);

        return (deploymentId, deploymentCode);
    }

    public async Task AddPamId(AddPamRequest request)
    {
        await using var conn = CreateConnection();
        await conn.OpenAsync();

        await using var cmd = CreateStoredProcedureCommand("sp_add_pam_id", conn);
        AddValue(cmd, "@deployment_id", request.deployment_id);
        AddValue(cmd, "@pam_reference", request.pam_id);
        AddValue(cmd, "@user_id", request.user_id);

        await cmd.ExecuteNonQueryAsync();
    }

    public Task LockDeployment(LockRequest request)
    {
        return ExecuteDeploymentStatusUpdateAsync(
            "sp_lock_deployment",
            request.DeploymentId,
            request.StatusId,
            request.UserId);
    }

    public Task RejectDeployment(RejectRequest request)
    {
        return ExecuteDeploymentStatusUpdateAsync(
            UpdateDeploymentStatusProcedure,
            request.DeploymentId,
            request.StatusId,
            request.UserId);
    }

    public async Task RequestDeploymentApprovalAsync(RequestApprovalDto request)
    {
        await using var conn = CreateConnection();
        await conn.OpenAsync();

        await using var cmd = CreateStoredProcedureCommand("sp_request_deployment_approval", conn);
        AddValue(cmd, "@deployment_id", request.Deployment_Id);
        AddValue(cmd, "@approver_id", request.Approver_Id);
        AddValue(cmd, "@requested_by", request.Requested_By);

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<bool> ApproveDeploymentAsync(ApproveDeploymentRequest request)
    {
        try
        {
            await using var con = CreateConnection();
            await con.OpenAsync();

            await using var cmd = CreateStoredProcedureCommand("sp_approve_deployment", con);
            AddValue(cmd, "@deployment_id", request.DeploymentId);
            AddValue(cmd, "@approved_by", request.ApprovedBy);
            AddValue(cmd, "@remarks", request.Remarks);

            await cmd.ExecuteNonQueryAsync();

            return true;
        }
        catch (SqlException ex)
        {
            _logger.LogWarning(
                ex,
                "SQL rejected approval for deployment {DeploymentId} by user {ApprovedBy}.",
                request.DeploymentId,
                request.ApprovedBy);

            throw new Exception(ex.Message, ex);
        }
    }

    public Task RequesterReviewDeployment(RequesterReviewRequest request)
    {
        return ExecuteDeploymentStatusUpdateAsync(
            UpdateDeploymentStatusProcedure,
            request.DeploymentId,
            request.StatusId,
            request.UserId);
    }

    public Task CloseDeployment(CloseRequest request)
    {
        return ExecuteDeploymentStatusUpdateAsync(
            UpdateDeploymentStatusProcedure,
            request.DeploymentId,
            request.StatusId,
            request.UserId);
    }

    public async Task AddComment(DeploymentComment request)
    {
        await using var conn = CreateConnection();
        await conn.OpenAsync();

        await using var cmd = CreateStoredProcedureCommand("sp_add_deployment_comment", conn);
        AddValue(cmd, "@deployment_id", request.DeploymentId);
        AddValue(cmd, "@comment_text", request.CommentText);
        AddValue(cmd, "@user_id", request.UserId);
        AddValue(cmd, "@remarks", request.Remarks);
        AddValue(cmd, "@attachment", request.Attachment);
        AddValue(cmd, "@screenshots", request.Screenshots);

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<DeploymentVersionDetails?> GetDeploymentVersionDetails(
        int deploymentId,
        int versionNumber)
    {
        await using var conn = CreateConnection();
        await conn.OpenAsync();

        const string sql = """
SELECT TOP 1 *
FROM dbo.vw_deployment_version_details
WHERE deployment_id = @deploymentId
AND version_number = @versionNumber
ORDER BY version_id DESC
""";

        await using var cmd = new SqlCommand(sql, conn);
        AddValue(cmd, "@deploymentId", deploymentId);
        AddValue(cmd, "@versionNumber", versionNumber);

        await using var reader = await cmd.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
        {
            return null;
        }

        return new DeploymentVersionDetails
        {
            deployment_id = Convert.ToInt32(reader["deployment_id"]),
            version_number = Convert.ToInt32(reader["version_number"]),
            database_id = reader["database_id"] as int?,
            database_name = reader["database_name"]?.ToString() ?? string.Empty,
            user_id = reader["user_id"] as int?,
            user_name = reader["user_name"]?.ToString() ?? string.Empty,
            display_name = reader["display_name"]?.ToString() ?? string.Empty,
            email = reader["email"]?.ToString() ?? string.Empty,
            reason = reader["reason"]?.ToString() ?? string.Empty,
            deploymentUrl = reader["deployment_url"]?.ToString() ?? string.Empty,
            prNumber = reader["pr_number"]?.ToString() ?? string.Empty,
            changeRequest = reader["change_request"]?.ToString() ?? string.Empty,
            prApprovalUrl = reader["pr_approval_url"]?.ToString() ?? string.Empty,
            remarks = reader["Remarks"]?.ToString() ?? string.Empty,
            sqlScript = reader["SqlScript"]?.ToString() ?? string.Empty,
            amended_at = reader["amended_at"] as DateTime?
        };
    }

    public async Task<int> GetLatestDeploymentVersion(int deploymentId)
    {
        await using var conn = CreateConnection();
        await conn.OpenAsync();

        const string sql = """
SELECT ISNULL(MAX(version_number),1)
FROM tb_deployment_versions
WHERE deployment_id = @deploymentId
""";

        await using var cmd = new SqlCommand(sql, conn);
        AddValue(cmd, "@deploymentId", deploymentId);

        var result = await cmd.ExecuteScalarAsync();

        return Convert.ToInt32(result);
    }

    public async Task<(int versionId, int versionNumber)> DeploymentAmend(
        AmendDeploymentRequest request)
    {
        await using var conn = CreateConnection();
        await conn.OpenAsync();

        await using var cmd = CreateStoredProcedureCommand("sp_amend_deployment", conn);
        AddValue(cmd, "@deployment_id", request.DeploymentId);
        AddValue(cmd, "@reason", request.Reason);
        AddValue(cmd, "@user_id", request.UserId);
        AddValue(cmd, "@deployment_url", request.DeploymentUrl);
        AddValue(cmd, "@change_request", request.ChangeRequest);
        AddValue(cmd, "@pr_number", request.PrNumber);
        AddValue(cmd, "@pr_approval_url", request.PrApprovalUrl);
        AddValue(cmd, "@SqlScript", request.SqlScript);
        AddValue(cmd, "@Remarks", request.Remarks);

        await using var reader = await cmd.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return
            (
                Convert.ToInt32(reader["version_id"]),
                Convert.ToInt32(reader["version_number"])
            );
        }

        throw new Exception("Failed to create deployment version");
    }

    public async Task<(int Id, string Code)> GetDeploymentById(int deploymentId)
    {
        await using var conn = CreateConnection();
        await conn.OpenAsync();

        const string sql = """
SELECT deployment_id, deployment_code
FROM tb_deployments
WHERE deployment_id = @id
""";

        await using var cmd = new SqlCommand(sql, conn);
        AddValue(cmd, "@id", deploymentId);

        await using var reader = await cmd.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return (
                reader.GetInt32(0),
                reader.GetString(1)
            );
        }

        throw new Exception("Deployment not found");
    }

    private SqlConnection CreateConnection()
    {
        var connectionString = _config.GetConnectionString(DefaultConnectionName);

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                $"Connection string '{DefaultConnectionName}' is not configured.");
        }

        return new SqlConnection(connectionString);
    }

    private static SqlCommand CreateStoredProcedureCommand(
        string procedureName,
        SqlConnection connection)
    {
        return new SqlCommand(procedureName, connection)
        {
            CommandType = CommandType.StoredProcedure
        };
    }

    private static void AddValue(SqlCommand command, string parameterName, object? value)
    {
        command.Parameters.AddWithValue(parameterName, value ?? DBNull.Value);
    }

    private static void AddMaxNVarChar(
        SqlCommand command,
        string parameterName,
        string? value,
        bool nullIfWhiteSpace = false)
    {
        command.Parameters.Add(new SqlParameter(parameterName, SqlDbType.NVarChar)
        {
            Size = -1,
            Value = nullIfWhiteSpace && string.IsNullOrWhiteSpace(value)
                ? DBNull.Value
                : value ?? (object)DBNull.Value
        });
    }

    private async Task ExecuteDeploymentStatusUpdateAsync(
        string procedureName,
        int deploymentId,
        object? statusId,
        int userId)
    {
        await using var conn = CreateConnection();
        await conn.OpenAsync();

        await using var cmd = CreateStoredProcedureCommand(procedureName, conn);
        AddValue(cmd, "@deployment_id", deploymentId);
        AddValue(cmd, "@status_id", statusId);
        AddValue(cmd, "@user_id", userId);

        await cmd.ExecuteNonQueryAsync();
    }

    private static async Task AddDeploymentFilesAsync(
        SqlConnection connection,
        int deploymentId,
        IEnumerable<IFormFile>? files,
        int requestedBy)
    {
        if (files is null)
        {
            return;
        }

        foreach (var file in files)
        {
            await using var fileCmd = CreateStoredProcedureCommand("sp_add_deployment_file", connection);
            AddValue(fileCmd, "@deployment_id", deploymentId);
            AddValue(fileCmd, "@file_name", file.FileName);
            AddValue(fileCmd, "@file_url", file.FileName);
            AddValue(fileCmd, "@user_id", requestedBy);

            await fileCmd.ExecuteNonQueryAsync();
        }
    }

    private static async Task ShareDeploymentWithUsersAsync(
        SqlConnection connection,
        int deploymentId,
        IEnumerable<int>? sharedUsers,
        int requestedBy)
    {
        if (sharedUsers is null)
        {
            return;
        }

        foreach (var user in sharedUsers)
        {
            await using var userCmd = CreateStoredProcedureCommand("sp_share_deployment_user", connection);
            AddValue(userCmd, "@deployment_id", deploymentId);
            AddValue(userCmd, "@user_id", user);
            AddValue(userCmd, "@shared_by", requestedBy);

            await userCmd.ExecuteNonQueryAsync();
        }
    }

    private static async Task ShareDeploymentWithTeamsAsync(
        SqlConnection connection,
        int deploymentId,
        IEnumerable<int>? sharedTeams,
        int requestedBy)
    {
        if (sharedTeams is null)
        {
            return;
        }

        foreach (var team in sharedTeams)
        {
            await using var teamCmd = CreateStoredProcedureCommand("sp_share_deployment_team", connection);
            AddValue(teamCmd, "@deployment_id", deploymentId);
            AddValue(teamCmd, "@team_id", team);
            AddValue(teamCmd, "@shared_by", requestedBy);

            await teamCmd.ExecuteNonQueryAsync();
        }
    }
}
