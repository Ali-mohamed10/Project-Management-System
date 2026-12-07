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

    public AttachmentsController(IAttachmentService attachmentService, ApplicationDbContext context)
    {
        _attachmentService = attachmentService;
        _context = context;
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
