using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using CivicConnect.Models;
using CivicConnect.Models.ViewModels.Home;
using CivicConnect.Services.Abstractions;

namespace CivicConnect.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IEventService _eventService;

    public HomeController(ILogger<HomeController> logger, IEventService eventService)
    {
        _logger = logger;
        _eventService = eventService;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var upcomingEvents = await _eventService.GetUpcomingAsync(take: 5, ct);

        var vm = new HomeIndexVm
        {
            UpcomingEvents = upcomingEvents.Select(e => new HomeEventCardVm
            {
                Id = e.Id,
                Title = e.Title,
                Description = e.Description,
                Location = e.Location,
                StartsAt = e.StartsAt,
                EndsAt = e.EndsAt,
                ImagePath = e.ImagePath
            }).ToList()
        };

        return View(vm);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}