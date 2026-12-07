using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.Interfaces.Services;
using TaskFlow.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Infrastructure.Persistence;

namespace TaskFlow.Web.Controllers;

[Authorize]
public class AttachmentsController : Controller
{
    private readonly IAttachmentService _attachmentService;

    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public AttachmentsController(IAttachmentService attachmentService, ApplicationDbContext context, IWebHostEnvironment environment)
    {
        _attachmentService = attachmentService;
        _context = context;
        _environment = environment;
    }

    private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UploadForTask(int taskId, IFormFile file)
    {
        if (!await CanAccessTaskAsync(taskId)) return NotFound();
        var result = await _attachmentService.UploadAsync(file, EntityRelationType.TaskItem, taskId, CurrentUserId);

        TempData["StatusMessage"] = result.Succeeded
            ? "File uploaded successfully."
            : string.Join(" ", result.Errors);

        return RedirectToAction("Details", "Tasks", new { id = taskId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UploadForProject(int projectId, IFormFile file)
    {
        if (!await CanAccessProjectAsync(projectId)) return NotFound();
        var result = await _attachmentService.UploadAsync(file, EntityRelationType.Project, projectId, CurrentUserId);

        TempData["StatusMessage"] = result.Succeeded
            ? "File uploaded successfully."
            : string.Join(" ", result.Errors);

        return RedirectToAction("Details", "Projects", new { id = projectId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, string returnController, int returnId)
    {
        var result = await _attachmentService.DeleteAsync(id, CurrentUserId);
        TempData["StatusMessage"] = result.Succeeded ? "Attachment removed." : string.Join(" ", result.Errors);

        return returnController == "Projects"
            ? RedirectToAction("Details", "Projects", new { id = returnId })
            : RedirectToAction("Details", "Tasks", new { id = returnId });
    }
    [HttpGet]
    public async Task<IActionResult> Download(int id)
    {
        var attachment = await _context.Attachments.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);
        if (attachment == null) return NotFound();
        var allowed = attachment.TaskItemId is int taskId
            ? await CanAccessTaskAsync(taskId)
            : attachment.ProjectId is int projectId && await CanAccessProjectAsync(projectId);
        if (!allowed) return NotFound();

        var root = Path.GetFullPath(Path.Combine(_environment.ContentRootPath, "App_Data", "uploads"));
        var relative = attachment.FilePath.Replace('\\', '/');
        if (!relative.StartsWith("uploads/", StringComparison.Ordinal)) return NotFound();
        var fullPath = Path.GetFullPath(Path.Combine(root, relative["uploads/".Length..]));
        var prefix = root.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
        if (!fullPath.StartsWith(prefix, OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal)
            || !System.IO.File.Exists(fullPath)) return NotFound();

        Response.Headers["X-Content-Type-Options"] = "nosniff";
        Response.Headers["Cache-Control"] = "private, no-store";
        return PhysicalFile(fullPath, "application/octet-stream", attachment.FileName);
    }

    private Task<bool> CanAccessProjectAsync(int id)
    {
        var userId = CurrentUserId;
        var admin = User.IsInRole("Admin");
        return _context.Projects.AnyAsync(p => p.Id == id &&
            (admin || p.OwnerId == userId || p.Members.Any(m => m.UserId == userId)));
    }

    private Task<bool> CanAccessTaskAsync(int id)
    {
        var userId = CurrentUserId;
        var admin = User.IsInRole("Admin");
        return _context.TaskItems.AnyAsync(t => t.Id == id && !t.Project.IsDeleted &&
            (admin || t.CreatedByUserId == userId ||
             t.Assignments.Any(a => a.UserId == userId) ||
             t.Project.OwnerId == userId || t.Project.Members.Any(m => m.UserId == userId)));
    }
}
