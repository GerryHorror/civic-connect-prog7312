using CivicConnect.Models.Domain;
using CivicConnect.Models.ViewModels.Admin;
using CivicConnect.Models.ViewModels.Common;
using CivicConnect.Services.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CivicConnect.Infrastructure.ControllerResponses;

namespace CivicConnect.Controllers;

// Only accessible by users in the Admin role
[Authorize(Roles = AppRoles.Admin)]
public sealed class AdminController : Controller
{
    private readonly IAdminIssueFlowService _flow;

    // Injects the flow service for admin issue management
    public AdminController(IAdminIssueFlowService flow) => _flow = flow;

    // Shows the admin issues page, with optional category and sorting
    [HttpGet]
    public async Task<IActionResult> Issues(Category? category, Category? categoryFilter, SortOptionsVm? sort, CancellationToken ct)
        => (await _flow.GetIssuesPageAsync(new AdminIssuesPageRequest(category, categoryFilter, sort), ct))
            .ToActionResult(this);

    // Updates the progress of an issue (0-100), supports both JSON and regular form posts
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetProgress(Guid id, int value, CancellationToken ct)
    {
        var accept = Request.Headers["Accept"].ToString();
        return (await _flow.SetProgressAsync(new AdminSetProgressRequest(id, value, accept), ct))
            .ToActionResult(this);
    }

    // Updates the status of an issue
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateIssueStatus(Guid id, IssueStatus status, string? note, CancellationToken ct)
    {
        var accept = Request.Headers["Accept"].ToString();
        return (await _flow.UpdateIssueStatusAsync(new AdminUpdateIssueStatusRequest(id, status, note ?? string.Empty, accept), ct))
            .ToActionResult(this);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateIssuePriority(Guid id, int priority, CancellationToken ct)
    {
        var accept = Request.Headers["Accept"].ToString();
        return (await _flow.UpdateIssuePriorityAsync(new AdminUpdateIssuePriorityRequest(id, priority, accept), ct))
            .ToActionResult(this);
    }

    // Events management
    [HttpGet]
    public async Task<IActionResult> Events(CancellationToken ct)
        => (await _flow.GetEventsAsync(ct)).ToActionResult(this);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateEvent(AdminEventFormVm form, CancellationToken ct)
        => (await _flow.CreateEventAsync(new AdminEventFormRequest(form, ModelState), ct))
            .ToActionResult(this);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteEvent(Guid id, CancellationToken ct)
        => (await _flow.DeleteEventAsync(id, ct)).ToActionResult(this);
}
