using System.ComponentModel.DataAnnotations;

namespace CivicConnect.Models.ViewModels.Common.Validation;

// Validates that an uploaded file's content type is in the allowed list
public sealed class AllowedContentTypesAttribute : ValidationAttribute
{
    // Allowed content types (MIME types) compared without case sensitivity
    private readonly HashSet<string> _allowed;

    // Capture the allowed content types from the attribute parameters
    public AllowedContentTypesAttribute(params string[] allowed) =>
        _allowed = new HashSet<string>(allowed, StringComparer.OrdinalIgnoreCase);

    // Validates the file's content type against the allowed list
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is IFormFile file && !_allowed.Contains(file.ContentType ?? string.Empty))
            return new ValidationResult(ErrorMessage ?? "This file type is not allowed.");
        return ValidationResult.Success;
    }
}