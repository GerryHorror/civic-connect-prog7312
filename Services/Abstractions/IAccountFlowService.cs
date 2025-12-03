using System.Security.Claims;
using CivicConnect.Infrastructure.ControllerResponses;
using Microsoft.AspNetCore.Mvc;

namespace CivicConnect.Services.Abstractions;

public interface IAccountFlowService
{
    ControllerResponse ShowLogin(string? returnUrl);

    Task<ControllerResponse> LoginAsync(AccountLoginRequest request, CancellationToken ct);

    ControllerResponse ShowRegister();

    Task<ControllerResponse> RegisterAsync(AccountRegisterRequest request, CancellationToken ct);

    Task<ControllerResponse> LogoutAsync(CancellationToken ct);

    ControllerResponse ShowAccessDenied();

    ControllerResponse PostLogin(string? returnUrl, ClaimsPrincipal user, IUrlHelper urlHelper);
}

public sealed record AccountLoginRequest(string UserName, string Password, string? ReturnUrl);

public sealed record AccountRegisterRequest(string UserName, string Password);
