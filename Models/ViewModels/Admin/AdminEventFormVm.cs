using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace CivicConnect.Models.ViewModels.Admin;

public sealed class AdminEventFormVm
{
    [Required]
    [MaxLength(160)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }

    [Required]
    [Display(Name = "Category")]
    public string Category { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Location { get; set; }

    [Display(Name = "Start time")]
    public DateTimeOffset StartsAt { get; set; } = DateTimeOffset.UtcNow.AddHours(1);

    [Display(Name = "End time")]
    public DateTimeOffset? EndsAt { get; set; }

    [Display(Name = "Event image")]
    public IFormFile? Image { get; set; }
}
