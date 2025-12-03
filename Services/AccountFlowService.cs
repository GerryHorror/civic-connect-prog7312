using System.Security.Claims;
using CivicConnect.Infrastructure.ControllerResponses;
using CivicConnect.Models.Domain;
using CivicConnect.Services.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace CivicConnect.Services;

public sealed class AccountFlowService : IAccountFlowService
{
    private readonly IAuthService _authService;

    public AccountFlowService(IAuthService authService)
    {
        _authService = authService;
    }

    public ControllerResponse ShowLogin(string? returnUrl)
        => ControllerResponse.View(configure: controller =>
        {
            controller.ViewBag.ReturnUrl = returnUrl;
            controller.ViewBag.Error = null;
        });

    public async Task<ControllerResponse> LoginAsync(AccountLoginRequest request, CancellationToken ct)
    {
        var (ok, err) = await _authService.LoginAsync(request.UserName, request.Password, ct);

        if (!ok)
        {
            var message = string.IsNullOrWhiteSpace(err) ? "Invalid username or password." : err;
            return ControllerResponse.View(configure: controller =>
            {
                controller.ViewBag.Error = message;
                controller.ViewBag.ReturnUrl = request.ReturnUrl;
            });
        }

        return ControllerResponse.RedirectToAction("PostLogin", "Account", new { request.ReturnUrl });
    }

    public ControllerResponse ShowRegister() => ControllerResponse.View();

    public async Task<ControllerResponse> RegisterAsync(AccountRegisterRequest request, CancellationToken ct)
    {
        var (ok, err) = await _authService.RegisterAsync(request.UserName, request.Password, admin: false, ct);
        if (!ok)
        {
            return ControllerResponse.View(configure: controller =>
            {
                controller.ViewBag.Error = err;
            });
        }

        return ControllerResponse.RedirectToAction("Login", "Account", configure: controller =>
        {
            controller.TempData["ToastSuccess"] = "Account created. You can log in now.";
        });
    }

    public async Task<ControllerResponse> LogoutAsync(CancellationToken ct)
    {
        await _authService.LogoutAsync(ct);
        return ControllerResponse.RedirectToAction("Login", "Account");
    }

    public ControllerResponse ShowAccessDenied() => ControllerResponse.View();

    public ControllerResponse PostLogin(string? returnUrl, ClaimsPrincipal user, IUrlHelper urlHelper)
    {
        if (!string.IsNullOrWhiteSpace(returnUrl) && urlHelper.IsLocalUrl(returnUrl))
        {
            return ControllerResponse.Redirect(returnUrl);
        }

        return user.IsInRole(AppRoles.Admin)
            ? ControllerResponse.RedirectToAction("Issues", "Admin")
            : ControllerResponse.RedirectToAction("Index", "Home");
    }
}
