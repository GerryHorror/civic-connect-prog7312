using CivicConnect.Infrastructure.ControllerResponses;
using CivicConnect.Models.Domain;
using CivicConnect.Models.ViewModels.Admin;
using CivicConnect.Models.ViewModels.Common;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace CivicConnect.Services.Abstractions;

public interface IAdminIssueFlowService
{
    Task<ControllerResponse> GetIssuesPageAsync(AdminIssuesPageRequest request, CancellationToken ct);

    Task<ControllerResponse> SetProgressAsync(AdminSetProgressRequest request, CancellationToken ct);

    Task<ControllerResponse> UpdateIssueStatusAsync(AdminUpdateIssueStatusRequest request, CancellationToken ct);

    Task<ControllerResponse> UpdateIssuePriorityAsync(AdminUpdateIssuePriorityRequest request, CancellationToken ct);

    Task<ControllerResponse> GetEventsAsync(CancellationToken ct);

    Task<ControllerResponse> CreateEventAsync(AdminEventFormRequest request, CancellationToken ct);

    Task<ControllerResponse> DeleteEventAsync(Guid id, CancellationToken ct);
}

public sealed record AdminIssuesPageRequest(Category? Category, Category? CategoryFilter, SortOptionsVm? Sort);

public sealed record AdminSetProgressRequest(Guid Id, int Value, string? AcceptHeader);

public sealed record AdminUpdateIssueStatusRequest(Guid Id, IssueStatus Status, string Note, string? AcceptHeader);

public sealed record AdminUpdateIssuePriorityRequest(Guid Id, int Priority, string? AcceptHeader);

public sealed record AdminEventFormRequest(AdminEventFormVm Form, ModelStateDictionary ModelState);
