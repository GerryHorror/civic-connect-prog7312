using CivicConnect.Models.Domain;

namespace CivicConnect.Services;

// Manages event notifications using a priority queue
// Events with earlier start dates get higher priority (processed first)
// This ensures urgent reminders for soon-to-happen events are sent before distant ones
public sealed class EventNotificationQueue
{
    private readonly object _sync = new();

    // Priority queue where events with earlier start times (lower DateTimeOffset values) have higher priority
    // This is the core data structure - it automatically keeps events sorted by urgency
    private readonly PriorityQueue<EventNotification, DateTimeOffset> _queue = new();

    // Track which events are already queued to prevent duplicates
    // Using a HashSet gives us O(1) lookup to check if an event is already enqueued
    private readonly HashSet<Guid> _enqueuedEventIds = new();

    public int Count
    {
        get
        {
            lock (_sync) return _queue.Count;
        }
    }

    // Add an event notification to the queue with a specific notification time
    // The notification time determines priority (earlier notifications = higher priority)
    // This allows scheduling reminders like "7 days before event" or "1 hour before event"
    public bool Enqueue(AdminEvent evt, NotificationType type, DateTimeOffset notificationTime)
    {
        if (evt is null) throw new ArgumentNullException(nameof(evt));

        lock (_sync)
        {
            // Create notification wrapper with event details
            var notification = new EventNotification
            {
                EventId = evt.Id,
                EventTitle = evt.Title,
                StartsAt = evt.StartsAt,
                Location = evt.Location,
                Type = type,
                EnqueuedAt = DateTimeOffset.UtcNow,
                NotificationAt = notificationTime
            };

            // Enqueue with the notification time as priority
            // The priority queue uses this to determine order
            // Earlier notification times (lower values) = higher priority
            // So a "7 days before" reminder gets processed before a "1 day before" reminder
            _queue.Enqueue(notification, notificationTime);

            return true;
        }
    }

    // Helper method to enqueue all reminder notifications for an event
    // Schedules notification reminders for an event at strategic time intervals.
    // Creates multiple notifications (7 days, 1 day, 1 hour before, and at start time).
    // The priority queue ensures notifications are processed in chronological order.
    // Business rules:
    // - Initial notifications only shown for events 1-7 days away (avoids UI clutter for distant events)
    // - 7-day reminders sent only for events more than 7 days out
    // - We don't send both initial and 7-day reminders (prevents duplicate near-term notifications)
    // - All past notification times are skipped (if event was added late or time has passed)
    public void EnqueueEventReminders(AdminEvent evt)
    {
        if (evt is null) throw new ArgumentNullException(nameof(evt));

        var now = DateTimeOffset.UtcNow;

        // Calculate how far in the future the event occurs
        var timeUntilEvent = evt.StartsAt - now;
        var daysUntilEvent = timeUntilEvent.TotalDays;

        lock (_sync)
        {
            // Clear any existing notifications for this event to prevent duplicates
            // This handles cases where event details are updated after initial scheduling
            if (_enqueuedEventIds.Contains(evt.Id))
            {
                Remove(evt.Id);
            }

            // Initial notification: sent for events between 1-7 days away
            // Rationale: Events beyond 7 days get dedicated 7-day reminders instead
            // Events within 1 day proceed directly to the day-of reminders
            // This window keeps users informed without overwhelming them with distant events
            if (timeUntilEvent > TimeSpan.FromDays(1) && timeUntilEvent <= TimeSpan.FromDays(7))
            {
                Enqueue(evt, NotificationType.Initial, now);
            }

            // 7-day advance reminder: only for events more than 7 days out
            // Gives users ample time to plan attendance for distant events
            if (daysUntilEvent > 7)
            {
                var sevenDaysBefore = evt.StartsAt.AddDays(-7);
                if (sevenDaysBefore > now)
                {
                    Enqueue(evt, NotificationType.SevenDaysBefore, sevenDaysBefore);
                }
            }

            // 1-day reminder: sent for events more than 1 day away
            // Final advance notice before day-of reminders begin
            if (daysUntilEvent > 1)
            {
                var oneDayBefore = evt.StartsAt.AddDays(-1);
                if (oneDayBefore > now)
                {
                    Enqueue(evt, NotificationType.OneDayBefore, oneDayBefore);
                }
            }

            // 1-hour reminder: last-minute notification before event begins
            // Helps users remember to attend or make final preparations
            if (daysUntilEvent > 0)
            {
                var oneHourBefore = evt.StartsAt.AddHours(-1);
                if (oneHourBefore > now)
                {
                    Enqueue(evt, NotificationType.OneHourBefore, oneHourBefore);
                }
            }

            // Event starting notification: sent exactly when event begins
            // Final alert that the event is now live/happening
            if (evt.StartsAt > now)
            {
                Enqueue(evt, NotificationType.EventStarting, evt.StartsAt);
            }

            _enqueuedEventIds.Add(evt.Id);
        }
    }

    // Remove and return the highest priority notification (event starting soonest)
    // Returns null if the queue is empty
    public EventNotification? DequeueNext()
    {
        lock (_sync)
        {
            if (_queue.Count == 0)
                return null;

            // Dequeue automatically returns the item with the lowest priority value
            // Because StartsAt is used as the priority, this returns the event starting soonest
            var notification = _queue.Dequeue();
            _enqueuedEventIds.Remove(notification.EventId);

            return notification;
        }
    }

    // Peek at the next notification without removing it
    // Useful for checking when the next reminder should be sent
    public EventNotification? PeekNext()
    {
        lock (_sync)
        {
            if (_queue.Count == 0)
                return null;

            // Peek gives us the highest priority item without removing it from the queue
            return _queue.Peek();
        }
    }

    // Check if a specific event is already in the notification queue
    public bool IsEnqueued(Guid eventId)
    {
        lock (_sync)
        {
            return _enqueuedEventIds.Contains(eventId);
        }
    }

    // Remove all notifications for a specific event
    // This is needed if an event gets cancelled or deleted
    // Note: PriorityQueue doesn't support direct removal by value,
    // so the queue has to be rebuilt without that event
    public bool Remove(Guid eventId)
    {
        lock (_sync)
        {
            if (!_enqueuedEventIds.Contains(eventId))
                return false;

            // Unfortunately, PriorityQueue doesn't have a Remove(item) method
            // We need to dequeue all items, filter out the target, then re-enqueue
            // This is O(n log n) but acceptable since removals are infrequent
            var temp = new List<(EventNotification notification, DateTimeOffset priority)>();

            while (_queue.Count > 0)
            {
                var notification = _queue.Dequeue();
                if (notification.EventId != eventId)
                {
                    // Keep this notification and re-add it afterwards
                    temp.Add((notification, notification.NotificationAt));
                }
            }

            // Re-enqueue all notifications except the removed one
            foreach (var (notification, priority) in temp)
            {
                _queue.Enqueue(notification, priority);
            }

            _enqueuedEventIds.Remove(eventId);
            return true;
        }
    }

    // Get all notifications that should be sent now or in the past
    // This is useful for batch processing overdue reminders
    public List<EventNotification> DequeueAllDue(DateTimeOffset now)
    {
        var due = new List<EventNotification>();

        lock (_sync)
        {
            // Keep peeking at the top of the queue
            // If the highest priority event's start time is in the past or now, process it
            while (_queue.Count > 0)
            {
                var next = _queue.Peek();

                // The queue is ordered by the notification time, so if the next item
                // is not due yet there is nothing else to process.
                if (next.NotificationAt > now)
                    break;

                // This notification is due - dequeue it and add to results.
                var notification = _queue.Dequeue();
                _enqueuedEventIds.Remove(notification.EventId);
                due.Add(notification);
            }
        }

        return due;
    }

    // Clear all notifications from the queue
    public void Clear()
    {
        lock (_sync)
        {
            _queue.Clear();
            _enqueuedEventIds.Clear();
        }
    }
}

// Represents a notification to be sent about an event
public sealed class EventNotification
{
    public Guid EventId { get; init; }
    public string EventTitle { get; init; } = string.Empty;
    public DateTimeOffset StartsAt { get; init; }
    public string? Location { get; init; }
    public NotificationType Type { get; init; }
    public DateTimeOffset EnqueuedAt { get; init; }
    public DateTimeOffset NotificationAt { get; init; }
}

// Types of event notifications
// These represent different reminder intervals for the same event
public enum NotificationType
{
    // Initial notification sent when event is created/updated (advance notice)
    Initial,

    // Reminder sent 7 days before event
    SevenDaysBefore,

    // Reminder sent 24 hours before event
    OneDayBefore,

    // Reminder sent 1 hour before event
    OneHourBefore,

    // Notification that event is starting now
    EventStarting
}
