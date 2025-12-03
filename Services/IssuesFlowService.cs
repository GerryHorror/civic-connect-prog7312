using System;
using System.Linq;
using System.Security.Claims;
using CivicConnect.Algorithms.Trees;
using CivicConnect.Infrastructure.ControllerResponses;
using CivicConnect.Mapping;
using CivicConnect.Models.Contracts;
using CivicConnect.Models.Domain;
using CivicConnect.Models.ViewModels.Common;
using CivicConnect.Models.ViewModels.Issues;
using CivicConnect.Services.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace CivicConnect.Services;

public sealed class IssuesFlowService : IIssuesFlowService
{
    private readonly IIssueService _issueService;
    private readonly IArchivedIssueService _archivedIssues;

    public IssuesFlowService(IIssueService issueService, IArchivedIssueService archivedIssues)
    {
        _issueService = issueService;
        _archivedIssues = archivedIssues;
    }

    public ControllerResponse ShowCreateForm()
    {
        var vm = new IssueCreateVm
        {
            CategoryOptions = SelectListBuilder.FromEnum<Category>()
        };

        return ControllerResponse.View(model: vm);
    }

    public async Task<ControllerResponse> CreateIssueAsync(IssueCreateRequest request, CancellationToken ct)
    {
        var vm = request.ViewModel;
        vm.CategoryOptions = SelectListBuilder.FromEnum<Category>();

        if (!request.ModelState.IsValid)
        {
            return ControllerResponse.View(model: vm);
        }

        try
        {
            // Claims-based id lookup keeps the service agnostic of cookie structure.
            var userId = request.User.FindFirstValue(ClaimTypes.NameIdentifier)
                         ?? throw new InvalidOperationException("User identifier is missing.");

            var issueId = await _issueService.SubmitAsync(vm.ToDto(), userId, ct);

            if (vm.File is not null && vm.File.Length > 0)
            {
                // Stream attachment straight into the service to avoid buffering the file in memory.
                await using var stream = vm.File.OpenReadStream();
                await _issueService.AttachFileAsync(
                    issueId,
                    vm.File.FileName,
                    vm.File.ContentType ?? "application/octet-stream",
                    vm.File.Length,
                    stream,
                    ct);
            }

            return ControllerResponse.RedirectToAction("Index", "Issues", configure: controller =>
            {
                controller.TempData["ToastSuccess"] = "Issue submitted successfully";
            });
        }
        catch (Exception ex)
        {
            request.ModelState.AddModelError(string.Empty, $"Could not submit issue: {ex.Message}");
            return ControllerResponse.View(model: vm);
        }
    }

    public async Task<ControllerResponse> GetIndexAsync(IssueIndexRequest request, CancellationToken ct)
    {
        var sort = request.Sort ?? new SortOptionsVm();
        var category = request.Category ?? request.CategoryFilter;

        var userId = request.User.FindFirstValue(ClaimTypes.NameIdentifier)
                     ?? throw new InvalidOperationException("User identifier is missing.");
        var isAdmin = request.User.IsInRole(AppRoles.Admin);

        // Admins see everything, regular users only retrieve their own submissions.
        var summaries = isAdmin
            ? await _issueService.ListAllAsync(category, sort.ToSortOptions(), ct)
            : await _issueService.ListForUserAsync(userId, category, sort.ToSortOptions(), ct);

        var avl = new AvlTree<IssueSummary>();
        foreach (var summary in summaries)
        {
            avl.Insert(summary);
        }

        var orderedSummaries = avl.InOrderTraversal().ToList();
        var traversalSummary = orderedSummaries.Count == 0
            ? "No issues captured yet"
            : string.Join(" → ", orderedSummaries.Select(s => s.Id.ToString("N")[..6].ToUpperInvariant()));

        var archived = await _archivedIssues.SearchAsync(request.ArchivedSearch, 10, ct);

        var vm = new IssueListVm
        {
            Rows = orderedSummaries.ToRows(),
            Sort = sort,
            CategoryFilter = category,
            CategoryOptions = SelectListBuilder.FromEnum<Category>(),
            TreeTraversalSummary = traversalSummary,
            ArchivedIssues = archived.Select(a => new ArchivedIssueVm
            {
                Id = a.Id,
                Location = a.Location,
                CategoryText = a.CategoryText,
                Description = a.Description,
                ResolvedAt = a.ResolvedAt
            }).ToList(),
            ArchivedSearchQuery = request.ArchivedSearch ?? string.Empty
        };

        return ControllerResponse.View(model: vm);
    }

    public async Task<ControllerResponse> GetProgressAsync(Guid id, CancellationToken ct)
    {
        var progress = await _issueService.GetProgressAsync(id, ct);
        return ControllerResponse.Json(new { id, progress });
    }

    public async Task<ControllerResponse> GetDetailsAsync(Guid id, CancellationToken ct)
    {
        var issue = await _issueService.GetAsync(id, ct);
        if (issue is null)
        {
            return ControllerResponse.NotFound();
        }

        var progress = await _issueService.GetProgressAsync(id, ct);
        var attachments = await _issueService.GetAttachmentsAsync(id, ct);

        var payload = new
        {
            id = issue.Id,
            location = issue.Location,
            category = issue.Category.ToString(),
            description = issue.Description,
            priority = issue.Priority.ToString(),
            createdAt = issue.CreatedAt.ToLocalTime().ToString("yyyy-MM-dd HH:mm"),
            progress,
            status = issue.Status.ToDisplayString(),
            attachments = attachments.Select(a => new
            {
                fileName = a.FileName,
                contentType = a.ContentType,
                sizeBytes = a.SizeBytes,
                uploadedAt = a.UploadedAt.ToLocalTime().ToString("yyyy-MM-dd HH:mm")
            })
        };

        return ControllerResponse.Json(payload);
    }
}
