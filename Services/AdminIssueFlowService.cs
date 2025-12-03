using System;
using System.Linq;
using CivicConnect.Infrastructure.ControllerResponses;
using CivicConnect.Mapping;
using CivicConnect.Models.Domain;
using CivicConnect.Models.ViewModels.Admin;
using CivicConnect.Models.ViewModels.Common;
using CivicConnect.Services.Abstractions;
using Microsoft.AspNetCore.Http;

namespace CivicConnect.Services;

public sealed class AdminIssueFlowService : IAdminIssueFlowService
{
    private readonly IAdminIssuesPageService _pageService;
    private readonly IIssueService _issueService;
    private readonly IEventService _eventService;

    public AdminIssueFlowService(
        IAdminIssuesPageService pageService,
        IIssueService issueService,
        IEventService eventService)
    {
        _pageService = pageService;
        _issueService = issueService;
        _eventService = eventService;
    }

    public async Task<ControllerResponse> GetIssuesPageAsync(AdminIssuesPageRequest request, CancellationToken ct)
    {
        var category = request.Category ?? request.CategoryFilter;
        var model = await _pageService.GetAsync(category, request.Sort, ct);
        return ControllerResponse.View("Issues", model);
    }

    public async Task<ControllerResponse> SetProgressAsync(AdminSetProgressRequest request, CancellationToken ct)
    {
        var clampedValue = Math.Clamp(request.Value, 0, 100);
        var ok = await _issueService.SetProgressAsync(request.Id, clampedValue, ct);

        // Content negotiation: Detect AJAX requests by inspecting Accept header.
        // AJAX detection strategy:
        // - JavaScript fetch() calls set Accept: application/json explicitly
        // - Browser form submissions send Accept: text/html,application/xhtml+xml,... (HTML first)
        // - By checking for "application/json" presence, we distinguish programmatic calls from user navigation
        // Response format decision:
        // - AJAX request → Return JSON payload (lightweight, for dashboard widgets to parse)
        // - Browser request → Redirect with TempData (traditional POST-Redirect-GET pattern)
        // Rationale: Dual response formats allow same endpoint to serve both SPA-style updates and full-page workflows.
        // Risk: If Accept header logic changes, API contracts break. This pattern must be consistent across all flow services.
        if (!string.IsNullOrWhiteSpace(request.AcceptHeader) &&
            request.AcceptHeader.Contains("application/json", StringComparison.OrdinalIgnoreCase))
        {
            // AJAX response: Return compact JSON payload for dashboard widget consumption
            var issue = await _issueService.GetAsync(request.Id, ct);
            var statusText = issue?.Status.ToDisplayString() ?? "Unknown";
            return ControllerResponse.Json(new { ok, id = request.Id, value = clampedValue, status = statusText });
        }

        return ControllerResponse.RedirectToAction("Issues", "Admin", configure: controller =>
        {
            controller.TempData[ok ? "ToastSuccess" : "ToastError"] = ok ? "Progress updated." : "Failed to update progress.";
        });
    }

    public async Task<ControllerResponse> UpdateIssueStatusAsync(AdminUpdateIssueStatusRequest request, CancellationToken ct)
    {
        var ok = await _issueService.UpdateStatusAsync(request.Id, request.Status, request.Note, ct);

        if (!string.IsNullOrWhiteSpace(request.AcceptHeader) &&
            request.AcceptHeader.Contains("application/json", StringComparison.OrdinalIgnoreCase))
        {
            // When the request was made over AJAX return both status and progress for bidirectional sync
            var statusText = request.Status.ToDisplayString();
            var progress = await _issueService.GetProgressAsync(request.Id, ct);
            return ControllerResponse.Json(new { ok, id = request.Id, status = statusText, value = progress });
        }

        return ControllerResponse.RedirectToAction("Issues", "Admin", configure: controller =>
        {
            controller.TempData[ok ? "ToastSuccess" : "ToastError"] = ok ? "Issue status updated." : "Failed to update issue status.";
        });
    }

    public async Task<ControllerResponse> UpdateIssuePriorityAsync(AdminUpdateIssuePriorityRequest request, CancellationToken ct)
    {
        var clamped = Math.Clamp(request.Priority, 1, 9);
        var ok = await _issueService.UpdatePriorityAsync(request.Id, clamped, ct);

        if (!string.IsNullOrWhiteSpace(request.AcceptHeader) &&
            request.AcceptHeader.Contains("application/json", StringComparison.OrdinalIgnoreCase))
        {
            return ControllerResponse.Json(new { ok, id = request.Id, priority = clamped });
        }

        return ControllerResponse.RedirectToAction("Issues", "Admin", configure: controller =>
        {
            controller.TempData[ok ? "ToastSuccess" : "ToastError"] = ok
                ? "Priority updated and heap rebalanced."
                : "Failed to update priority.";
        });
    }

    public async Task<ControllerResponse> GetEventsAsync(CancellationToken ct)
    {
        var vm = await BuildEventsVmAsync(new AdminEventFormVm(), ct);
        return ControllerResponse.View("Events", vm);
    }

    public async Task<ControllerResponse> CreateEventAsync(AdminEventFormRequest request, CancellationToken ct)
    {
        if (!request.ModelState.IsValid)
        {
            var invalidVm = await BuildEventsVmAsync(request.Form, ct);
            return ControllerResponse.View("Events", invalidVm);
        }

        string? imagePath = null;
        if (request.Form.Image is not null)
        {
            // Store the upload before writing to the repository so validation messages can include the public path.
            imagePath = await SaveImageAsync(request.Form.Image, ct);
        }

        var input = new AdminEventInput(
            request.Form.Title,
            request.Form.Description,
            request.Form.Location,
            request.Form.Category,
            request.Form.StartsAt,
            request.Form.EndsAt,
            imagePath);

        var (ok, error, _) = await _eventService.CreateAsync(input, ct);
        if (!ok)
        {
            request.ModelState.AddModelError(string.Empty, error ?? "Could not create event.");
            var vm = await BuildEventsVmAsync(request.Form, ct);
            return ControllerResponse.View("Events", vm);
        }

        return ControllerResponse.RedirectToAction("Events", "Admin", configure: controller =>
        {
            controller.TempData["ToastSuccess"] = "Event saved.";
        });
    }

    public async Task<ControllerResponse> DeleteEventAsync(Guid id, CancellationToken ct)
    {
        var (ok, error) = await _eventService.DeleteAsync(id, ct);
        return ControllerResponse.RedirectToAction("Events", "Admin", configure: controller =>
        {
            if (ok)
            {
                controller.TempData["ToastSuccess"] = "Event removed.";
            }
            else
            {
                controller.TempData["ToastError"] = error ?? "Could not remove event.";
            }
        });
    }

    private async Task<AdminEventsVm> BuildEventsVmAsync(AdminEventFormVm form, CancellationToken ct)
    {
        var now = DateTimeOffset.UtcNow;
        var upcoming = await _eventService.GetUpcomingAsync(20, ct);
        var recent = await _eventService.GetRecentAsync(10, ct);

        if (form.StartsAt == default)
        {
            // Pre-fill the start time to one hour ahead so new events never default to the past.
            form.StartsAt = DateTimeOffset.Now.AddHours(1);
        }

        return new AdminEventsVm
        {
            Upcoming = upcoming.Select(e => e.ToRow(now)).ToList(),
            Recent = recent.Select(e => e.ToRow(now)).ToList(),
            Form = form
        };
    }

    private static async Task<string?> SaveImageAsync(IFormFile file, CancellationToken ct)
    {
        // Validate file
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

        if (!allowedExtensions.Contains(extension))
        {
            return null;
        }

        if (file.Length > 5 * 1024 * 1024) // 5MB max
        {
            return null;
        }

        // Generate unique filename
        var fileName = $"{Guid.NewGuid()}{extension}";
        var uploadsDir = Path.Combine("wwwroot", "uploads", "events");
        var filePath = Path.Combine(uploadsDir, fileName);

        // Ensure directory exists
        Directory.CreateDirectory(uploadsDir);

        // Save file
        await using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream, ct);

        // Return web path
        return $"/uploads/events/{fileName}";
    }
}
