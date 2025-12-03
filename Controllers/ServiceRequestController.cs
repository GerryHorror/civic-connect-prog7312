using CivicConnect.Services.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CivicConnect.Controllers;

// Controller for service request status tracking with BST sorting, heap ranking, and graph visualisation
[Authorize]
public sealed class ServiceRequestController : Controller
{
    private readonly IServiceRequestService _service;

    public ServiceRequestController(IServiceRequestService service)
    {
        _service = service;
    }

    // Displays the service request status list with optional category and status filters
    // Shows BST traversal summary and heap priority rankings
    [HttpGet]
    public async Task<IActionResult> Index(string? category, string? status, CancellationToken ct)
    {
        var vm = await _service.GetListAsync(User.Identity?.Name ?? string.Empty, User.IsInRole("Admin"), category, status, ct);
        return View(vm);
    }

    // Displays detailed information for a specific service request including history timeline.
    // Content negotiation: Returns JSON or HTML based on Accept header.
    // - Accept: application/json → Returns JSON response (for AJAX/API clients)
    // - Accept: text/html (default) → Returns Razor view (for browser navigation)
    // This pattern allows the same endpoint to serve both traditional page loads
    // and dynamic JavaScript-driven updates without duplicating controller logic.
    [HttpGet]
    public async Task<IActionResult> Details(Guid id, CancellationToken ct)
    {
        var vm = await _service.GetDetailsAsync(id, ct);
        if (vm is null) return NotFound();

        // Check Accept header for content negotiation
        // AJAX requests from JavaScript typically set Accept: application/json
        if (Request.Headers["Accept"].ToString().Contains("application/json", StringComparison.OrdinalIgnoreCase))
        {
            return Json(new
            {
                requestId = vm.RequestId,
                referenceCode = vm.ReferenceCode,
                citizenName = vm.CitizenName,
                category = vm.Category,
                description = vm.Description,
                priorityLabel = vm.PriorityLabel,
                status = vm.Status,
                dateCreated = vm.DateCreated,
                history = vm.History.Select(h => new
                {
                    timestamp = h.Timestamp,
                    status = h.Status,
                    note = h.Note
                })
            });
        }

        // Default: return HTML view for browser requests
        return View(vm);
    }

    // Displays workflow tracking with BFS traversal route and MST edges for a service request.
    // Content negotiation: Returns JSON or HTML based on Accept header.
    // - Accept: application/json → Returns JSON response (for AJAX/API clients)
    // - Accept: text/html (default) → Returns Razor view (for browser navigation)
    // This allows JavaScript to fetch tracking data dynamically without full page reload.
    [HttpGet]
    public async Task<IActionResult> Track(Guid id, CancellationToken ct)
    {
        var vm = await _service.TrackAsync(id, ct);
        if (vm is null) return NotFound();

        // Check Accept header for content negotiation
        if (Request.Headers["Accept"].ToString().Contains("application/json", StringComparison.OrdinalIgnoreCase))
        {
            return Json(new
            {
                requestId = vm.RequestId,
                referenceCode = vm.ReferenceCode,
                citizenName = vm.CitizenName,
                currentStatus = vm.CurrentStatus,
                traversalRoute = vm.TraversalRoute,
                mstEdges = vm.MstEdges,
                heapPriorityExplanation = vm.HeapPriorityExplanation
            });
        }

        // Default: return HTML view for browser requests
        return View(vm);
    }
}
