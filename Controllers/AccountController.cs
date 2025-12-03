using CivicConnect.Models.Domain;
using CivicConnect.Services.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using CivicConnect.Infrastructure.ControllerResponses;

namespace CivicConnect.Controllers;

// Handles user account actions like login, register, and logout
public sealed class AccountController : Controller
{
    private readonly IAccountFlowService _flow;
    private readonly IUrlHelperFactory _urlHelperFactory;

    // Injects the flow service and URL helper factory
    public AccountController(IAccountFlowService flow, IUrlHelperFactory urlHelperFactory)
    {
        _flow = flow;
        _urlHelperFactory = urlHelperFactory;
    }

    // Shows the login page
    [HttpGet, AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
        => _flow.ShowLogin(returnUrl).ToActionResult(this);

    // Handles login form submission
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string userName, string password, string? returnUrl, CancellationToken ct)
        => (await _flow.LoginAsync(new AccountLoginRequest(userName, password, returnUrl), ct))
            .ToActionResult(this);

    // Shows the registration page
    [HttpGet, AllowAnonymous]
    public IActionResult Register() => _flow.ShowRegister().ToActionResult(this);

    // Handles registration form submission
    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(string userName, string password, CancellationToken ct)
        => (await _flow.RegisterAsync(new AccountRegisterRequest(userName, password), ct))
            .ToActionResult(this);

    // Logs the user out
    [HttpPost]
    public async Task<IActionResult> Logout(CancellationToken ct)
        => (await _flow.LogoutAsync(ct)).ToActionResult(this);

    // Shows the access denied page
    [HttpGet]
    public IActionResult Denied() => _flow.ShowAccessDenied().ToActionResult(this); // simple "Access denied" page

    // Handles post-login redirects based on user role
    [Authorize]
    [HttpGet]
    public IActionResult PostLogin(string? returnUrl = null)
    {
        var urlHelper = _urlHelperFactory.GetUrlHelper(ControllerContext);
        return _flow.PostLogin(returnUrl, User, urlHelper).ToActionResult(this);
    }
}
