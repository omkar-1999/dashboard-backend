
using DBADeploymentAPI.Models;
using DBADeploymentAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Security.Cryptography;

namespace DBADeploymentAPI.Controllers;

[ApiController]
[Route("api/deployments")]
public class DeploymentController : ControllerBase
{
    private readonly DBADeploymentAPI.Services.DeploymentService _service;

    public DeploymentController(DBADeploymentAPI.Services.DeploymentService service)
    {
        _service = service;
    }

    [HttpPost]

    public async Task<IActionResult> CreateDeployment([FromForm] CreateDeploymentRequest request)
    {
        try
        {
            // 🔥 USE THIS INSTEAD OF Console.WriteLine
            System.Diagnostics.Debug.WriteLine("----- CONTROLLER START -----");
            System.Diagnostics.Debug.WriteLine("SqlScript: " + request.SqlScript);
            System.Diagnostics.Debug.WriteLine("Remarks: " + request.Remarks);
            System.Diagnostics.Debug.WriteLine("ScheduleAt: " + request.ScheduleAt);

            foreach (var key in Request.Form.Keys)
            {
                System.Diagnostics.Debug.WriteLine("FORM KEY: " + key);
            }

            System.Diagnostics.Debug.WriteLine("----- CONTROLLER END -----");
            // 1. Save deployment in DB
            var result = await _service.CreateDeployment(request);

            var deploymentId = result.id;
            var deploymentCode = result.Code;

            // 2. Save files
            var basePath = @"\\sinsql25uat\D$\ImplementationLogs";
            var folderName = string.IsNullOrEmpty(deploymentCode)
                ? deploymentId.ToString()
                : deploymentCode;

            var deploymentFolder = Path.Combine(
    basePath,
    folderName,
    "v1"
);

            // SAVE SCREENSHOTS
            if (request.Screenshots != null && request.Screenshots.Count > 0)
            {
                var screenshotFolder = Path.Combine(deploymentFolder, "Screenshots");

                if (!Directory.Exists(screenshotFolder))
                {
                    Directory.CreateDirectory(screenshotFolder);
                }

                int count = 1;

                foreach (var file in request.Screenshots)
                {
                    if (file != null && file.Length > 0)
                    {
                        var fileName = $"screenshot_{count++}.png";
                        var filePath = Path.Combine(screenshotFolder, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }
                    }
                }
            }

            // Always create folder
            if (!Directory.Exists(deploymentFolder))
            {
                Directory.CreateDirectory(deploymentFolder);
            }

            // If files exist → save them
            if (request.Files != null && request.Files.Count > 0)
            {
                foreach (var file in request.Files)
                {
                    if (file != null && file.Length > 0)
                    {
                        var filePath = Path.Combine(deploymentFolder, file.FileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }
                    }
                }
            }

            return Ok(new
            {
                message = "Deployment Created",
                deployment_id = deploymentId,
                deployment_code = deploymentCode
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                error = ex.Message,
                stack = ex.StackTrace
            });
        }


    }

    [HttpPost("amend")]
    public async Task<IActionResult> DeploymentAmend(
    [FromForm] AmendDeploymentRequest request)
    {
        try
        {
            //---------------------------------------------------
            // CREATE VERSION USING SP
            //---------------------------------------------------

            var versionResult = await _service.DeploymentAmend(request);

            //---------------------------------------------------
            // GET DEPLOYMENT
            //---------------------------------------------------

            var deployment = await _service.GetDeploymentById(request.DeploymentId);

            var deploymentCode = deployment.Code;

            //---------------------------------------------------
            // VERSION FOLDER
            //---------------------------------------------------

            var basePath = @"\\sinsql25uat\D$\ImplementationLogs";

            var versionFolder = Path.Combine(
                basePath,
                deploymentCode,
                $"v{versionResult.versionNumber}"
            );

            Directory.CreateDirectory(versionFolder);

            //---------------------------------------------------
            // SCREENSHOTS
            //---------------------------------------------------

            if (request.Screenshots != null &&
                request.Screenshots.Count > 0)
            {
                var screenshotFolder =
                    Path.Combine(versionFolder, "Screenshots");

                Directory.CreateDirectory(screenshotFolder);

                int count = 1;

                foreach (var file in request.Screenshots)
                {
                    if (file != null && file.Length > 0)
                    {
                        var fileName = $"screenshot_{count++}.png";

                        var filePath =
                            Path.Combine(screenshotFolder, fileName);

                        using var stream =
                            new FileStream(filePath, FileMode.Create);

                        await file.CopyToAsync(stream);
                    }
                }
            }

            //---------------------------------------------------
            // FILES
            //---------------------------------------------------

            if (request.Files != null &&
                request.Files.Count > 0)
            {
                foreach (var file in request.Files)
                {
                    if (file != null && file.Length > 0)
                    {
                        var filePath =
                            Path.Combine(versionFolder, file.FileName);

                        using var stream =
                            new FileStream(filePath, FileMode.Create);

                        await file.CopyToAsync(stream);
                    }
                }
            }

            //---------------------------------------------------
            // RESPONSE
            //---------------------------------------------------

            return Ok(new
            {
                message = "Deployment amended successfully",
                deployment_id = request.DeploymentId,
                version_id = versionResult.versionId,
                version_number = versionResult.versionNumber
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                error = ex.Message
            });
        }
    }
    [HttpPost("lock")]
    public async Task<IActionResult> LockDeployment([FromBody] LockRequest request)
    {
        try
        {
            await _service.LockDeployment(request);  // 👈 call service

            return Ok(new { message = "Deployment locked successfully" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                error = ex.Message
            });
        }
    }
    [HttpPost("reject")]
    public async Task<IActionResult> RejectDeployment([FromBody] RejectRequest request)
    {
        try
        {
            await _service.RejectDeployment(request);  // 👈 call service

            return Ok(new { message = "Deployment Rejected" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                error = ex.Message
            });
        }
    }

    [HttpPost("request-approval")]
    public async Task<IActionResult> RequestApproval([FromBody] RequestApprovalDto request)
    {
        if (request.Deployment_Id <= 0 || request.Approver_Id <= 0 || request.Requested_By <= 0)
        {
            return BadRequest("Invalid input.");
        }

        try
        {
            await _service.RequestDeploymentApprovalAsync(request);

            return Ok(new
            {
                message = "Deployment sent for approval successfully"
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }

    [HttpPost("approve")]
    public async Task<IActionResult> ApproveDeployment([FromBody] ApproveDeploymentRequest request)
    {
        if (request.DeploymentId <= 0 || request.ApprovedBy <= 0)
        {
            return BadRequest("Invalid input.");
        }

        try
        {
            var result = await _service.ApproveDeploymentAsync(request);

            return Ok(new
            {
                message = "Deployment approved successfully"
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }

    [HttpPost("requesterreview")]
    public async Task<IActionResult> RequesterReviewDeployment([FromBody] RequesterReviewRequest request)
    {
        try
        {
            await _service.RequesterReviewDeployment(request);  // 👈 call service

            return Ok(new { message = "Deployment Rejected" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                error = ex.Message
            });
        }
    }
    [HttpPost("close")]
    public async Task<IActionResult> CloseDeployment([FromBody] CloseRequest request)
    {
        try
        {
            await _service.CloseDeployment(request);  // 👈 call service

            return Ok(new { message = "Deployment Closed" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                error = ex.Message
            });
        }
    }
    [HttpGet("file/{deploymentCode}/v{versionNumber}/{*fileName}")]
    public IActionResult GetFile(
        string deploymentCode,
        int versionNumber,
        string fileName)
    {
        var basePath = @"\\sinsql25uat\D$\ImplementationLogs";

        var filePath = Path.Combine(
            basePath,
            deploymentCode,
            $"v{versionNumber}",
            fileName
        );

        if (!System.IO.File.Exists(filePath))
            return NotFound();

        return PhysicalFile(
            filePath,
            "application/octet-stream",
            Path.GetFileName(filePath)
        );
    }
    [HttpGet("files/{deploymentCode}/v{versionNumber}")]
    public IActionResult GetDeploymentFiles(
        string deploymentCode,
        int versionNumber)
    {
        var basePath = @"\\sinsql25uat\D$\ImplementationLogs";

        var deploymentFolder = Path.Combine(
            basePath,
            deploymentCode,
            $"v{versionNumber}"
        );

        if (!Directory.Exists(deploymentFolder))
            return Ok(new List<object>());

        var files = Directory.GetFiles(deploymentFolder)
            .Where(f => !f.Contains("Screenshots"))
            .Select(f => new
            {
                name = Path.GetFileName(f),
                url =
                    $"/api/deployments/file/{deploymentCode}/v{versionNumber}/{Path.GetFileName(f)}"
            });

        return Ok(files);
    }
    [HttpGet("screenshots/{deploymentCode}/v{versionNumber}")]
    public IActionResult GetScreenshots(
        string deploymentCode,
        int versionNumber)
    {
        var basePath = @"\\sinsql25uat\D$\ImplementationLogs";

        var screenshotFolder = Path.Combine(
            basePath,
            deploymentCode,
            $"v{versionNumber}",
            "Screenshots"
        );

        if (!Directory.Exists(screenshotFolder))
            return Ok(new List<object>());

        var screenshots = Directory.GetFiles(screenshotFolder)
            .Select(f => new
            {
                name = Path.GetFileName(f),
                url =
                    $"/api/deployments/file/{deploymentCode}/v{versionNumber}/Screenshots/{Path.GetFileName(f)}"
            });

        return Ok(screenshots);
    }
    [HttpPost("pam")]
    public async Task<IActionResult> AddPamId([FromBody] AddPamRequest request)
    {
        try
        {
            await _service.AddPamId(request);

            return Ok(new { message = "PAM ID added successfully" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                error = ex.Message
            });
        }
    }
    [HttpPost("add-comment")]
    public async Task<IActionResult> AddComment([FromForm] AddCommentRequest request)
    {
        try
        {
            var deployment = await _service.GetDeploymentById(request.DeploymentId);
            var deploymentCode = deployment.Code;

            // Get latest/current version number
            // Preferably pass VersionNumber from frontend request
            // OR fetch latest version from DB

            // Get latest deployment version from DB
            var latestVersion =
                await _service.GetLatestDeploymentVersion(request.DeploymentId);

            int versionNumber = latestVersion;

            var basePath = @"\\sinsql25uat\D$\ImplementationLogs";

            var versionFolder = Path.Combine(
                basePath,
                deploymentCode,
                $"v{versionNumber}",
                "DBA"
            );

            var commentFolder = Path.Combine(versionFolder, "Comments");

            var screenshotFolder = Path.Combine(
                versionFolder,
                "Screenshots"
            );

            // Ensure folders exist
            Directory.CreateDirectory(commentFolder);
            Directory.CreateDirectory(screenshotFolder);

            // =========================
            // ✅ ATTACHMENTS (keep name)
            // =========================
            List<string> attachmentPaths = new List<string>();

            if (request.Attachments != null)
            {
                foreach (var file in request.Attachments)
                {
                    if (file.Length > 0)
                    {
                        var fileName = file.FileName; // ✅ KEEP ORIGINAL NAME
                        var filePath = Path.Combine(commentFolder, fileName);

                        // Handle duplicate names
                        int count = 1;
                        while (System.IO.File.Exists(filePath))
                        {
                            var name = Path.GetFileNameWithoutExtension(file.FileName);
                            var ext = Path.GetExtension(file.FileName);
                            fileName = $"{name}_{count++}{ext}";
                            filePath = Path.Combine(commentFolder, fileName);
                        }

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        attachmentPaths.Add(
                            $"v{versionNumber}/DBA/Comments/{fileName}"
                        );
                    }
                }
            }

            // =========================
            // ✅ SCREENSHOTS (screenshot1,2…)
            // =========================
            List<string> screenshotPaths = new List<string>();

            int existingCount = Directory.GetFiles(screenshotFolder).Length;
            int counter = existingCount + 1;

            if (request.Screenshots != null)
            {
                foreach (var file in request.Screenshots)
                {
                    if (file.Length > 0)
                    {
                        var fileName = $"screenshot{counter++}.png";
                        var filePath = Path.Combine(screenshotFolder, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        screenshotPaths.Add(
                            $"v{versionNumber}/DBA/Screenshots/{fileName}"
                        );
                    }
                }
            }

            // =========================
            // ✅ SAVE TO DB
            // =========================
            var dbRequest = new DeploymentComment
            {
                DeploymentId = request.DeploymentId,
                CommentText = request.CommentText,
                UserId = request.UserId,
                Remarks = request.Remarks,
                Attachment = string.Join(",", attachmentPaths),
                Screenshots = string.Join(",", screenshotPaths)
            };

            await _service.AddComment(dbRequest);

            return Ok(new { message = "Comment added successfully" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                error = ex.Message
            });
        }
    }

}
