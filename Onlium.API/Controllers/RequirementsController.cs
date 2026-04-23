using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Onlium.API.Data;
using Onlium.API.Models;

namespace Onlium.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RequirementsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public RequirementsController(AppDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    [Authorize]
    [HttpPost("upload/{applicationId}")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadRequirement(
        Guid applicationId,
        IFormFile file,
        [FromForm] string requirementType)
    {
        if (file == null || file.Length == 0)
            return BadRequest(new { message = "No file uploaded." });

        if (string.IsNullOrWhiteSpace(requirementType))
            return BadRequest(new { message = "Requirement type is required." });

        var application = await _context.EnrollmentApplications
            .FirstOrDefaultAsync(x => x.Id == applicationId);

        if (application == null)
            return NotFound(new { message = "Application not found." });

        var webRootPath = _environment.WebRootPath;
        if (string.IsNullOrWhiteSpace(webRootPath))
        {
            webRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        }

        var uploadFolder = Path.Combine(webRootPath, "uploads", "requirements");

        if (!Directory.Exists(uploadFolder))
        {
            Directory.CreateDirectory(uploadFolder);
        }

        var extension = Path.GetExtension(file.FileName);
        var savedFileName = $"{Guid.NewGuid()}{extension}";
        var fullPath = Path.Combine(uploadFolder, savedFileName);

        await using (var stream = new FileStream(fullPath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        var requirement = new RequirementDocument
        {
            Id = Guid.NewGuid(),
            ApplicationId = applicationId,
            RequirementType = requirementType,
            FilePath = $"/uploads/requirements/{savedFileName}"
        };

        _context.RequirementDocuments.Add(requirement);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            id = requirement.Id,
            applicationId = requirement.ApplicationId,
            requirementType = requirement.RequirementType,
            filePath = requirement.FilePath,
            originalFileName = file.FileName,
            message = "Requirement uploaded successfully."
        });
    }
}