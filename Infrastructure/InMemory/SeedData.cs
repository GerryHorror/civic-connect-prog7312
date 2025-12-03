using CivicConnect.Models.Contracts;
using CivicConnect.Models.Domain;
using CivicConnect.Services.Abstractions;
using CivicConnect.Services.Security;

namespace CivicConnect.Infrastructure.InMemory;

public static class SeedData
{
    private static readonly Random Rng = new();

    // Using a single list of unique usernames to match the AppUser model.
    private static readonly string[] UserNames = {
        "Aaliyah", "BenC", "ChloeD", "DavidF", "EmilyG", "FatimaH", "GarethJ", "HannahK", "IsaacL", "JabuN"
    };

    private static readonly string[] Locations = {
        "Sea Point Promenade", "V&A Waterfront", "Kloof Street, Gardens", "Rondebosch Common", "Long Street, CBD",
        "Canal Walk, Century City", "Claremont Main Road", "Observatory Station", "Woodstock Exchange", "Constantia Nek"
    };

    private static readonly (Category cat, string desc)[] IssueTemplates = {
        (Category.Water, "Significant water leak reported near the main fountain."),
        (Category.Water, "Low water pressure affecting the entire block for 3 days."),
        (Category.Electricity, "Streetlight out on the corner, it's been dark for a week."),
        (Category.Electricity, "Power box has been vandalised and is sparking."),
        (Category.Roads, "Deep pothole causing traffic to swerve dangerously."),
        (Category.Roads, "Traffic light is stuck on red, causing major delays."),
        (Category.Waste, "Public bins are overflowing, waste is blowing into the street."),
        (Category.Waste, "Illegal dumping of building rubble on the vacant lot."),
        (Category.Parks, "Playground swing is broken and poses a safety risk."),
        (Category.Parks, "Park irrigation system is broken, flooding the footpath."),
        (Category.Other, "Noise complaint about construction work after hours.")
    };

    public static async Task InitialiseAsync(IUserRepository users, IIssueService issues, CancellationToken ct = default)
    {
        // admin user
        var admin = CreateUser("admin", true);
        await users.CreateAsync(admin, ct);

        // Define status distribution for realistic data
        var statuses = new[] {
            IssueStatus.New,
            IssueStatus.Received,
            IssueStatus.InProgress,
            IssueStatus.PendingReview,
            IssueStatus.Resolved
        };

        // Create 10 unique, realistic users from the list
        foreach (var userName in UserNames)
        {
            var u = CreateUser(userName, false);
            await users.CreateAsync(u, ct);

            // Seed a variety of issues (4 to 6) for each user with different statuses
            int numberOfIssues = Rng.Next(4, 7);
            for (int j = 0; j < numberOfIssues; j++)
            {
                var template = IssueTemplates[Rng.Next(IssueTemplates.Length)];
                var location = Locations[Rng.Next(Locations.Length)];

                var dto = new IssueDto
                {
                    Location = $"{location}",
                    Category = template.cat,
                    Description = template.desc,
                    Priority = Rng.Next(1, 10) // Random priority from 1-9
                };
                var issueId = await issues.SubmitAsync(dto, u.Id, ct);

                // Assign different statuses to issues for variety
                // Create a distribution: 20% New, 25% Received, 30% In Progress, 15% Pending Review, 10% Resolved
                var statusIndex = Rng.Next(100);
                IssueStatus status = statusIndex switch
                {
                    < 20 => IssueStatus.New,
                    < 45 => IssueStatus.Received,
                    < 75 => IssueStatus.InProgress,
                    < 90 => IssueStatus.PendingReview,
                    _ => IssueStatus.Resolved
                };

                // Update the issue status if it's not New (since New is the default)
                if (status != IssueStatus.New)
                {
                    await issues.UpdateStatusAsync(issueId, status, $"Initial status set during seeding: {status.ToDisplayString()}", ct);
                }
            }
        }

        static AppUser CreateUser(string name, bool admin)
        {
            var (hash, salt) = PasswordHasher.HashNew("Pass@123"); // shared demo password
            return new AppUser(Guid.NewGuid().ToString("N"), name, hash, salt, admin ? AppRoles.Admin : AppRoles.User);
        }
    }
}