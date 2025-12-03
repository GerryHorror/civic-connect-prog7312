using CivicConnect.Infrastructure.ControllerResponses;
using CivicConnect.Models.Domain;
using CivicConnect.Models.ViewModels.Common;
using CivicConnect.Models.ViewModels.Issues;
using CivicConnect.Services.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CivicConnect.Controllers;

// Handles issue reporting and listing for authenticated users
[Authorize]
public sealed class IssuesController : Controller
{
    private readonly IIssuesFlowService _flow;

    // Injects the flow service
    public IssuesController(IIssuesFlowService flow) => _flow = flow;

    // Shows the issue creation form
    // GET: /Issues/Create
    [HttpGet]
    public IActionResult Create()
        => _flow.ShowCreateForm().ToActionResult(this);

    // Handles issue creation form submission
    // POST: /Issues/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(IssueCreateVm vm, CancellationToken ct)
        => (await _flow.CreateIssueAsync(new IssueCreateRequest(vm, User, ModelState), ct))
            .ToActionResult(this);

    // Shows the list of issues for the current user (or all if admin)
    // GET: /Issues
    [HttpGet]
    public async Task<IActionResult> Index(Category? category, Category? categoryFilter, SortOptionsVm? sort, string? archivedSearch, CancellationToken ct)
        => (await _flow.GetIndexAsync(new IssueIndexRequest(category, categoryFilter, sort, User, archivedSearch), ct))
            .ToActionResult(this);

    // Returns the progress of a specific issue as JSON
    // GET: /Issues/Progress/{id}
    // Used for polling the engagement label
    [HttpGet]
    public async Task<IActionResult> Progress(Guid id, CancellationToken ct)
        => (await _flow.GetProgressAsync(id, ct)).ToActionResult(this);

    // Returns the full details of a specific issue as JSON
    // GET: /Issues/Details/{id}
    // Used for displaying issue details in a modal
    [HttpGet]
    public async Task<IActionResult> Details(Guid id, CancellationToken ct)
        => (await _flow.GetDetailsAsync(id, ct)).ToActionResult(this);
}
