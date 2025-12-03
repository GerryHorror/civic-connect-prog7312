using CivicConnect.Models.Domain;
using CivicConnect.Models.ViewModels.Common;
using CivicConnect.Models.ViewModels.ServiceRequests;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CivicConnect.Models.ViewModels.Issues;

// ViewModel for the issue list page. Includes a collection of issue rows, sorting options, and an optional category filter.
public sealed class IssueListVm
{
    public IEnumerable<IssueListRowVm> Rows { get; init; } = Enumerable.Empty<IssueListRowVm>();

    public SortOptionsVm Sort { get; init; } = new();

    public Category? CategoryFilter { get; init; }

    // Dropdown options for Category (built in controller via helper)
    public IEnumerable<SelectListItem> CategoryOptions { get; init; } = Array.Empty<SelectListItem>();

    // Human-readable description of the AVL inorder traversal used on the listing
    public string TreeTraversalSummary { get; init; } = string.Empty;

    public IEnumerable<ArchivedIssueVm> ArchivedIssues { get; init; } = Enumerable.Empty<ArchivedIssueVm>();

    public string ArchivedSearchQuery { get; init; } = string.Empty;

    // Top priority service requests from heap for admin dashboard
    public List<TopPriorityRequestVm> TopPriorityRequests { get; init; } = new();
}
