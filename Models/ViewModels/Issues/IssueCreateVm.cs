using System.ComponentModel.DataAnnotations;
using CivicConnect.Models.Domain;
using CivicConnect.Models.ViewModels.Common.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CivicConnect.Models.ViewModels.Issues;

// ViewModel for creating a new issue report. Includes location, category, description, and optional file upload.
public sealed class IssueCreateVm
{
    [Display(Name = "Location or Address")]
    [Required, StringLength(200, MinimumLength = 3)]
    public string Location { get; set; } = string.Empty;

    [Display(Name = "Category")]
    [Required]
    public Category Category { get; set; }

    [Display(Name = "Description")]
    [Required, StringLength(2000, MinimumLength = 10)]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Attachment (optional)")]
    [MaxFileSize(5 * 1024 * 1024, ErrorMessage = "Max file size is 5 MB.")]
    [AllowedContentTypes("image/png", "image/jpeg", "application/pdf", ErrorMessage = "Only PNG, JPEG, or PDF files are allowed.")]
    public IFormFile? File { get; set; }

    // Dropdown options for Category (built in controller via helper)
    public IEnumerable<SelectListItem> CategoryOptions { get; set; } = Array.Empty<SelectListItem>();
}