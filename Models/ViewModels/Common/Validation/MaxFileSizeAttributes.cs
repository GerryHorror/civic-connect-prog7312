using System.ComponentModel.DataAnnotations;

namespace CivicConnect.Models.ViewModels.Common.Validation;

// Attribute to validate the maximum file size of an uploaded file.
public sealed class MaxFileSizeAttribute : ValidationAttribute
{
    // Maximum file size in bytes.
    private readonly long _maxBytes;

    public MaxFileSizeAttribute(long maxBytes) => _maxBytes = maxBytes;

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is IFormFile file && file.Length > _maxBytes)
            return new ValidationResult(ErrorMessage ?? $"File must be ≤ {_maxBytes} bytes.");
        return ValidationResult.Success;
    }
}