using System.Security.Claims;
using CivicConnect.Infrastructure.ControllerResponses;
using CivicConnect.Models.Domain;
using CivicConnect.Models.ViewModels.Common;
using CivicConnect.Models.ViewModels.Issues;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace CivicConnect.Services.Abstractions;

public interface IIssuesFlowService
{
    ControllerResponse ShowCreateForm();

    Task<ControllerResponse> CreateIssueAsync(IssueCreateRequest request, CancellationToken ct);

    Task<ControllerResponse> GetIndexAsync(IssueIndexRequest request, CancellationToken ct);

    Task<ControllerResponse> GetProgressAsync(Guid id, CancellationToken ct);

    Task<ControllerResponse> GetDetailsAsync(Guid id, CancellationToken ct);
}

public sealed record IssueCreateRequest(IssueCreateVm ViewModel, ClaimsPrincipal User, ModelStateDictionary ModelState);

public sealed record IssueIndexRequest(Category? Category, Category? CategoryFilter, SortOptionsVm? Sort, ClaimsPrincipal User, string? ArchivedSearch);
