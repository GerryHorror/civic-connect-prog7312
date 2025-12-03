using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using CivicConnect.Models.Domain;

namespace CivicConnect.Services;

// Provides lightweight categorisation for events based on their metadata.
// Keeps everything on the server so the UI can expose rich filters without persisting additional schema.
public static class EventCategoryClassifier
{
    private static readonly (string Category, string[] Keywords)[] CategoryRules = new[]
    {
        ("Community & Civic", new[]
        {
            "community", "council", "public", "forum", "consultation", "governance"
        }),
        ("Environment & Sustainability", new[]
        {
            "environment", "green", "sustain", "clean-up", "cleanup", "water", "conservation",
            "climate", "biodiversity", "waste", "recycling", "garden", "tree"
        }),
        ("Safety & Resilience", new[]
        {
            "safety", "crime", "security", "emergency", "preparedness", "load shedding", "disaster"
        }),
        ("Infrastructure & Transport", new[]
        {
            "transport", "infrastructure", "road", "traffic", "housing", "spatial", "planning", "development"
        }),
        ("Business & Jobs", new[]
        {
            "employment", "business", "entrepreneur", "job", "market", "grant", "investment"
        }),
        ("Education & Skills", new[]
        {
            "training", "workshop", "education", "skills", "digital", "learning", "youth", "school"
        }),
        ("Health & Wellbeing", new[]
        {
            "health", "wellness", "care", "clinic", "vaccination", "fitness", "mental", "support"
        }),
        ("Arts & Culture", new[]
        {
            "art", "culture", "music", "heritage", "festival", "theatre", "creative", "performance"
        })
    };

    private static readonly IReadOnlyList<string> OrderedCategories =
        CategoryRules
            .Select(tuple => tuple.Category)
            .Append("Community & Civic")
            .Distinct()
            .OrderBy(value => value, StringComparer.Create(CultureInfo.InvariantCulture, ignoreCase: true))
            .ToList();

    public static string DetermineCategory(AdminEvent evt)
    {
        if (evt is null) return "Community & Civic";

        var haystack = string.Join(' ', new[]
        {
            evt.Title,
            evt.Description,
            evt.Location
        }).ToLowerInvariant();

        foreach (var (category, keywords) in CategoryRules)
        {
            if (keywords.Any(keyword => haystack.Contains(keyword)))
            {
                return category;
            }
        }

        return "Community & Civic";
    }

    public static IReadOnlyList<string> GetKnownCategories() => OrderedCategories;
}
