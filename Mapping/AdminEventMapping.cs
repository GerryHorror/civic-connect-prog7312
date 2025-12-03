using CivicConnect.Models.Domain;
using CivicConnect.Models.ViewModels.Admin;

namespace CivicConnect.Mapping;

public static class AdminEventMapping
{
    public static AdminEventRowVm ToRow(this AdminEvent adminEvent, DateTimeOffset now)
    {
        var isUpcoming = adminEvent.StartsAt >= now;
        var status = isUpcoming
            ? "Scheduled"
            : adminEvent.EndsAt.HasValue && adminEvent.EndsAt.Value >= now
                ? "In progress"
                : "Completed";

        return new AdminEventRowVm
        {
            Id = adminEvent.Id,
            Title = adminEvent.Title,
            Description = adminEvent.Description,
            Location = adminEvent.Location,
            ImagePath = adminEvent.ImagePath,
            StartsAtText = adminEvent.StartsAt.ToLocalTime().ToString("yyyy-MM-dd HH:mm"),
            EndsAtText = adminEvent.EndsAt?.ToLocalTime().ToString("yyyy-MM-dd HH:mm"),
            StatusBadge = status,
            IsUpcoming = isUpcoming
        };
    }
}
