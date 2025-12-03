using CivicConnect.Mapping;
using CivicConnect.Models.Domain;
using CivicConnect.Models.ViewModels.Common;
using CivicConnect.Models.ViewModels.Issues;
using CivicConnect.Services.Abstractions;

namespace CivicConnect.Services;

// Service for managing the admin issues page. Implements IAdminIssuesPageService.
public sealed class AdminIssuesPageService : IAdminIssuesPageService
{
    private readonly IIssueService _issues;
    private readonly IServiceRequestService _serviceRequests;

    public AdminIssuesPageService(IIssueService issues, IServiceRequestService serviceRequests)
    {
        _issues = issues;
        _serviceRequests = serviceRequests;
    }

    public async Task<IssueListVm> GetAsync(Category? category, SortOptionsVm? sort, CancellationToken ct)
    {
        sort ??= new SortOptionsVm();

        var summaries = await _issues.ListAllAsync(category, sort.ToSortOptions(), ct);
        var topPriority = await _serviceRequests.GetTopPriorityAsync(5, ct);

        return new IssueListVm
        {
            Rows = summaries.ToRows(),
            Sort = sort,
            CategoryFilter = category,
            CategoryOptions = SelectListBuilder.FromEnum<Category>(),
            TopPriorityRequests = topPriority
        };
    }
}