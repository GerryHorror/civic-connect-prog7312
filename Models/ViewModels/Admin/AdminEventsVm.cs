namespace CivicConnect.Models.ViewModels.Admin;

public sealed class AdminEventsVm
{
    public IReadOnlyList<AdminEventRowVm> Upcoming { get; init; } = Array.Empty<AdminEventRowVm>();
    public IReadOnlyList<AdminEventRowVm> Recent { get; init; } = Array.Empty<AdminEventRowVm>();

    public AdminEventFormVm Form { get; init; } = new();
}
