namespace CivicConnect.Services;

// In-memory store for user notifications that displays event reminders in the UI
// Using thread-safe operations because the background processor and web requests both access this concurrently
public sealed class UserNotificationStore
{
    // Lock object to ensure thread safety when multiple threads access the store at once
    private readonly object _sync = new();

    // Storing all notifications in a single global list so every user sees the same event reminders
    // Could extend this later to per-user notifications if needed
    // Keeping newest notifications at the front (index 0) so the UI never has to reverse or sort when displaying
    private readonly List<UserNotification> _globalNotifications = new();

    // Limiting to 50 notifications to avoid memory bloat
    // Old notifications get trimmed automatically when new ones come in
    private const int MaxNotifications = 50;

    // Add a notification to the store
    // This gets called by the background processor when it dequeues events from the priority queue
    public void AddNotification(UserNotification notification)
    {
        if (notification is null) throw new ArgumentNullException(nameof(notification));

        lock (_sync)
        {
            // Insert at index 0 so newest notifications appear first
            // This way the UI doesn't have to sort or reverse the list
            _globalNotifications.Insert(0, notification);

            // When the cap is exceeded, trim the oldest entries from the tail
            // This prevents memory from growing unbounded over time
            if (_globalNotifications.Count > MaxNotifications)
            {
                _globalNotifications.RemoveRange(MaxNotifications, _globalNotifications.Count - MaxNotifications);
            }
        }
    }

    // Fetch the most recent notifications for display
    // The UI calls this to populate the notification dropdown
    public List<UserNotification> GetRecent(int count = 10)
    {
        lock (_sync)
        {
            // Take the first N items (which are already sorted newest-first)
            var take = Math.Min(count, _globalNotifications.Count);
            return _globalNotifications.Take(take).ToList();
        }
    }

    // Count how many unread notifications exist
    // Used to show the red badge number on the notification bell
    public int GetUnreadCount()
    {
        lock (_sync)
        {
            return _globalNotifications.Count(n => !n.IsRead);
        }
    }

    // Mark a single notification as read when the user clicks on it
    // Returns false if the notification doesn't exist or was already read
    public bool MarkAsRead(Guid notificationId)
    {
        lock (_sync)
        {
            var notification = _globalNotifications.FirstOrDefault(n => n.Id == notificationId);
            if (notification is null || notification.IsRead)
                return false;

            notification.IsRead = true;
            return true;
        }
    }

    // Mark all notifications as read at once
    // Called when user clicks "Mark all read" button
    // Returns the count of notifications that were actually marked (for logging/feedback)
    public int MarkAllAsRead()
    {
        lock (_sync)
        {
            var count = 0;
            foreach (var notification in _globalNotifications.Where(n => !n.IsRead))
            {
                notification.IsRead = true;
                count++;
            }
            return count;
        }
    }

    // Wipe all notifications (mainly for testing purposes)
    public void Clear()
    {
        lock (_sync)
        {
            _globalNotifications.Clear();
        }
    }
}

// Represents a single notification that gets displayed to users in the dropdown
// These get created by the EventNotificationProcessor when it processes events from the priority queue
public sealed class UserNotification
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Message { get; init; } = string.Empty;
    public string? EventTitle { get; init; }
    public Guid? EventId { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public bool IsRead { get; set; }
    public NotificationType Type { get; init; }
}
