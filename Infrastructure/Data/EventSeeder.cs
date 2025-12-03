using CivicConnect.Models.Domain;
using CivicConnect.Services;
using CivicConnect.Services.Abstractions;

namespace CivicConnect.Infrastructure.Data;

public static class EventSeeder
{
    public static async Task SeedAsync(IEventRepository repo, EventNotificationQueue? queue = null, CancellationToken ct = default)
    {
        var now = DateTimeOffset.UtcNow;

        // Check whether the main bulk of events has already been seeded
        // If any events exist, skip the main seeding to avoid duplicates
        var existing = await repo.ListUpcomingAsync(DateTimeOffset.UtcNow.AddYears(-10), 1, ct);
        if (existing.Count == 0)
        {
            // No events exist yet, seed the main collection
            var events = GenerateCapeTownEvents(now);

            foreach (var ev in events)
            {
                await repo.AddAsync(ev, ct);

                // Enqueue reminder notifications for each event
                // The priority queue will order them by reminder time (not event start time)
                if (queue is not null && ev.StartsAt > now)
                {
                    queue.EnqueueEventReminders(ev);
                }
            }
        }

        // Always check and add these specific test events for POE demonstration
        // These are separate from the main seed so they get added even if other events exist
        // Check if they already exist by fetching all upcoming events and looking for the titles
        var allUpcoming = await repo.ListUpcomingAsync(DateTimeOffset.UtcNow.AddYears(-1), 100, ct);

        // Application restart recovery: re-queue all upcoming events into the priority queue.
        // Problem: EventNotificationQueue stores scheduled notifications in memory (not persisted to database).
        // Solution: On startup, fetch all upcoming events from the database and re-enqueue their reminders.
        // This ensures the notification system continues working after application restarts without losing scheduled notifications.
        // The priority queue will recalculate and schedule all notification times (7 days, 1 day, 1 hour, start time)
        // for each event, skipping any notification times that have already passed.
        if (queue is not null)
        {
            foreach (var existingEvent in allUpcoming.Where(e => e.StartsAt > now))
            {
                queue.EnqueueEventReminders(existingEvent);
            }
        }

        // Test event 1: 18th October
        if (!allUpcoming.Any(e => e.Title == "Community Safety Forum"))
        {
            var testEvent1 = new AdminEvent
            {
                Id = Guid.NewGuid(),
                Title = "Community Safety Forum",
                Description = "Public forum discussing neighbourhood safety initiatives and crime prevention strategies.",
                Location = "Cape Town Civic Centre",
                ImagePath = "/uploads/events/neighbourhoodwatch.jpg",
                StartsAt = new DateTimeOffset(2025, 10, 18, 14, 0, 0, now.Offset), // 18th October, 2pm
                EndsAt = new DateTimeOffset(2025, 10, 18, 17, 0, 0, now.Offset),
                CreatedAt = now,
                UpdatedAt = now
            };

            await repo.AddAsync(testEvent1, ct);

            // Schedule all reminder notifications for this test event
            if (queue is not null && testEvent1.StartsAt > now)
            {
                queue.EnqueueEventReminders(testEvent1);
            }
        }

        // Test event 2: 22nd October
        if (!allUpcoming.Any(e => e.Title == "Environmental Workshop"))
        {
            var testEvent2 = new AdminEvent
            {
                Id = Guid.NewGuid(),
                Title = "Environmental Workshop",
                Description = "Learn about sustainable living practices and reducing your carbon footprint in Cape Town.",
                Location = "Green Point Urban Park",
                ImagePath = "/uploads/events/biodiversity.jpg",
                StartsAt = new DateTimeOffset(2025, 10, 22, 10, 0, 0, now.Offset), // 22nd October, 10am
                EndsAt = new DateTimeOffset(2025, 10, 22, 13, 0, 0, now.Offset),
                CreatedAt = now,
                UpdatedAt = now
            };

            await repo.AddAsync(testEvent2, ct);

            // Schedule all reminder notifications for this test event
            if (queue is not null && testEvent2.StartsAt > now)
            {
                queue.EnqueueEventReminders(testEvent2);
            }
        }
    }

    private static List<AdminEvent> GenerateCapeTownEvents(DateTimeOffset now)
    {
        var events = new List<AdminEvent>();
        var random = new Random(42); // Fixed seed for consistency

        // Upcoming Cape Town events (next 3 months)
        var upcomingEvents = new[]
        {
            ("Community Clean-Up: Table Mountain", "Join us for a community-led clean-up initiative on Table Mountain trails. Bring gloves and bags - refreshments provided.", "Table Mountain National Park", "/uploads/events/tablemountain.jpg"),
            ("City Council Public Meeting", "Monthly public council meeting to discuss urban development, infrastructure projects, and community feedback.", "Cape Town City Hall", "/uploads/events/cityhall.jpg"),
            ("Water Conservation Workshop", "Learn practical water-saving techniques for homes and businesses during Cape Town's ongoing water management initiatives.", "Civic Centre Auditorium", "/uploads/events/waterworkshop.jpg"),
            ("Khayelitsha Youth Sports Day", "Annual sports day promoting youth development and community engagement through athletics and team sports.", "Khayelitsha Sports Complex", "/uploads/events/sportday.jpg"),
            ("Waste Management Information Session", "Information session on new recycling initiatives, waste separation, and collection schedule changes.", "Mitchell's Plain Community Hall", "/uploads/events/recycling.jpg"),
            ("V&A Waterfront Night Market", "Monthly night market featuring local artisans, food vendors, and live entertainment at the waterfront.", "V&A Waterfront Plaza", "/uploads/events/nightmarket.jpg"),
            ("Fire Safety Training for Residents", "Free fire safety training covering prevention, emergency response, and proper use of fire extinguishers.", "Cape Town Fire Station 3", "/uploads/events/firesafety.jpg"),
            ("Neighbourhood Watch Launch: Constantia", "Launch event for new neighbourhood watch programme. Meet local police and community safety volunteers.", "Constantia Community Centre", "/uploads/events/neighbourhoodwatch.jpg"),
            ("Public Transport Route Changes Forum", "Public forum to discuss proposed MyCiTi bus route changes and community transport needs.", "Cape Town Civic Centre", "/uploads/events/transport.jpg"),
            ("Heritage Day Celebration: District Six", "Commemoration event celebrating Cape Town's heritage with cultural performances, food, and exhibitions.", "District Six Museum", "/uploads/events/heritageday.jpg"),
            ("Environmental Summit: Biodiversity", "Annual summit on protecting Cape Town's unique biodiversity and addressing climate change impacts.", "CTICC Convention Centre", "/uploads/events/biodiversity.jpg"),
            ("Street Art Festival: Woodstock", "Celebration of local street art and graffiti culture with live painting, workshops, and guided tours.", "Woodstock Exchange", "/uploads/events/streetart.jpg"),
            ("Business Development Workshop", "Workshop for small business owners covering permits, funding opportunities, and municipal support services.", "Cape Town Business Hub", "/uploads/events/business.jpg"),
            ("Coastal Clean-Up Day: Camps Bay", "Beach clean-up initiative to protect marine life and keep our coastline beautiful. All ages welcome.", "Camps Bay Beach", "/uploads/events/beachcleanup.jpg"),
            ("Municipal Budget Public Hearing", "Public hearing on the proposed municipal budget. Residents can provide input on spending priorities.", "Cape Town City Hall", "/uploads/events/budget.jpg"),
        };

        // Past Cape Town events (last 2 months)
        var pastEvents = new[]
        {
            ("Road Safety Awareness Campaign", "Educational campaign on road safety, pedestrian rights, and responsible driving in Cape Town.", "Multiple Locations", "/uploads/events/roadsafety.jpg"),
            ("Community Garden Launch: Langa", "Opening ceremony for new community garden promoting food security and sustainable agriculture.", "Langa Community Space", "/uploads/events/communitygarden.jpg"),
            ("Digital Skills Training Programme", "Free digital literacy training for residents covering basic computer skills and internet safety.", "Cape Town Library", "/uploads/events/digitalskills.jpg"),
            ("Load Shedding Preparedness Talk", "Information session on coping with power outages, alternative energy solutions, and safety precautions.", "Sea Point Library", "/uploads/events/loadshedding.jpg"),
            ("Youth Employment Fair", "Job fair connecting young Cape Town residents with employers, training providers, and mentorship programmes.", "Cape Town Stadium", "/uploads/events/jobfair.jpg"),
            ("Elderly Care Services Information Day", "Information day on municipal services for senior citizens including healthcare, transport, and social support.", "Claremont Civic Centre", "/uploads/events/elderlycare.jpg"),
            ("Housing Development Consultation", "Community consultation on proposed affordable housing developments in the Cape Flats area.", "Athlone Stadium", "/uploads/events/housing.jpg"),
            ("Arts & Culture Grants Workshop", "Workshop on applying for municipal arts and culture grants to support local creative projects.", "Artscape Theatre", "/uploads/events/artsgrants.jpg"),
        };

        int eventId = 1;

        // Generate upcoming events
        foreach (var (title, desc, location, imagePath) in upcomingEvents)
        {
            var daysAhead = random.Next(7, 90);
            var startHour = random.Next(9, 18);
            var startDate = now.AddDays(daysAhead).Date.AddHours(startHour);
            var duration = random.Next(2, 5);

            events.Add(new AdminEvent
            {
                Id = Guid.NewGuid(),
                Title = title,
                Description = desc,
                Location = location,
                ImagePath = imagePath,
                StartsAt = startDate,
                EndsAt = startDate.AddHours(duration),
                CreatedAt = now.AddDays(-random.Next(1, 30)),
                UpdatedAt = now.AddDays(-random.Next(1, 30))
            });
            eventId++;
        }

        // Generate past events
        foreach (var (title, desc, location, imagePath) in pastEvents)
        {
            var daysAgo = random.Next(7, 60);
            var startHour = random.Next(9, 18);
            var startDate = now.AddDays(-daysAgo).Date.AddHours(startHour);
            var duration = random.Next(2, 5);

            events.Add(new AdminEvent
            {
                Id = Guid.NewGuid(),
                Title = title,
                Description = desc,
                Location = location,
                ImagePath = imagePath,
                StartsAt = startDate,
                EndsAt = startDate.AddHours(duration),
                CreatedAt = now.AddDays(-daysAgo - random.Next(1, 10)),
                UpdatedAt = now.AddDays(-daysAgo - random.Next(1, 10))
            });
            eventId++;
        }

        return events;
    }
}