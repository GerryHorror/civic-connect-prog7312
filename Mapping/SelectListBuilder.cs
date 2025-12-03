using Microsoft.AspNetCore.Mvc.Rendering;

namespace CivicConnect.Mapping;

// Builds select list items from enums for use in Razor Pages forms
public static class SelectListBuilder
{
    // Creates a list of SelectListItem from an enum type
    public static IEnumerable<SelectListItem> FromEnum<TEnum>() where TEnum : struct, Enum
    {
        foreach (var value in Enum.GetValues<TEnum>())
        {
            yield return new SelectListItem
            {
                Value = Convert.ToInt32(value).ToString(),
                Text = value.ToString()
            };
        }
    }
}