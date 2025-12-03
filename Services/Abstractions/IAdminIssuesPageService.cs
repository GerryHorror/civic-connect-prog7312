using CivicConnect.Models.Domain;
using CivicConnect.Models.ViewModels.Common;
using CivicConnect.Models.ViewModels.Issues;

namespace CivicConnect.Services.Abstractions;

// Service interface for managing the admin issues page. Includes method for retrieving and sorting issues.
public interface IAdminIssuesPageService
{
    Task<IssueListVm> GetAsync(Category? category, SortOptionsVm? sort, CancellationToken ct);
}