using CivicConnect.Models.Contracts;
using CivicConnect.Models.Domain;
using CivicConnect.Models.ViewModels.Common;
using CivicConnect.Models.ViewModels.Issues;
using CivicConnect.Models.ViewModels.ServiceRequests;

namespace CivicConnect.Mapping;

// Maps between view models and DTOs for issues and sorting
public static class ViewModelMapping
{
    // Converts IssueCreateVm to IssueDto for service layer
    public static IssueDto ToDto(this IssueCreateVm vm) =>
        new()
        {
            Location = vm.Location?.Trim() ?? string.Empty,
            Category = vm.Category,
            Description = vm.Description?.Trim() ?? string.Empty,
            Priority = null
        };

    // Converts SortOptionsVm to SortOptions for sorting logic
    public static SortOptions ToSortOptions(this SortOptionsVm vm) =>
        new()
        {
            Algorithm = vm.Algorithm,
            Key = vm.Key,
            Descending = vm.Descending
        };

    // Converts a list of IssueSummary objects to IssueListRowVm for display
    public static IEnumerable<IssueListRowVm> ToRows(this IEnumerable<IssueSummary> summaries)
    {
        foreach (var s in summaries)
        {
            yield return new IssueListRowVm
            {
                Id = s.Id,
                Location = s.Location,
                CategoryText = s.Category.ToString(),
                Description = s.Description,
                PriorityText = s.PriorityText,
                PriorityValue = s.PriorityValue,
                CreatedAt = s.CreatedAt,
                Progress = s.Progress,
                StatusText = s.StatusText,
                Attachments = s.AttachmentNames
            };
        }
    }

    public static ServiceRequestListItemVm ToVm(this ServiceRequest request, string priorityLabel, string status, string heapExplanation) =>
        new()
        {
            RequestId = request.RequestId,
            ReferenceCode = request.ReferenceCode,
            Category = request.Category.ToString(),
            PriorityLabel = priorityLabel,
            Status = status,
            DateCreated = request.DateCreated,
            HeapRankExplanation = heapExplanation
        };
}
