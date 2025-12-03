namespace CivicConnect.Models.ViewModels.Home;

// ViewModel for the home page index showing upcoming events
public sealed class HomeIndexVm
{
    public IReadOnlyList<HomeEventCardVm> UpcomingEvents { get; init; } = Array.Empty<HomeEventCardVm>();
}
