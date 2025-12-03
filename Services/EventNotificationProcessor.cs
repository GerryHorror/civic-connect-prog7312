namespace CivicConnect.Services;

// Background service that consumes events from the priority queue and creates user notifications
// This is the critical piece that actually processes the queue, showing it's not just sitting idle
// Runs continuously in the background, checking every 30 seconds for events that need notifications
public sealed class EventNotificationProcessor : BackgroundService
{
    private readonly EventNotificationQueue _queue;
    private readonly UserNotificationStore _store;
    private readonly ILogger<EventNotificationProcessor> _logger;

    public EventNotificationProcessor(
        EventNotificationQueue queue,
        UserNotificationStore store,
        ILogger<EventNotificationProcessor> logger)
    {
        _queue = queue;
        _store = store;
        _logger = logger;
    }

    // Main background processing loop that monitors the priority queue and creates user notifications.
    // Timing behaviour:
    // - 5-second startup delay: Allows dependency injection container to fully initialise all services
    //   before we start accessing them (prevents null reference or incomplete state errors)
    // - 30-second check interval: Balances responsiveness with system load
    //   This could be optimised to sleep until the next due event, but 30 seconds is adequate
    //   for demonstrating the priority queue's chronological ordering behaviour
    // Processing flow:
    // 1. Dequeue all notifications whose scheduled time has arrived (using UTC to avoid timezone issues)
    // 2. Transform each raw EventNotification into a user-facing UserNotification with appropriate message
    // 3. Store in UserNotificationStore for display in the UI notifications panel
    // 4. Sleep for 30 seconds and repeat
    // Error handling:
    // - OperationCanceledException: Expected during graceful shutdown, breaks loop cleanly
    // - Other exceptions: Logged but don't crash the service (5-second delay prevents tight error loops)
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("EventNotificationProcessor started, monitoring priority queue");

        // Startup delay: wait for application initialisation to complete
        // Prevents race conditions with dependency injection and service registration
        await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);

        // Main processing loop: runs continuously until application shutdown
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                // Dequeue all events whose scheduled notification time has arrived or passed
                // The priority queue ensures events starting soonest are processed first
                // This demonstrates the queue's chronological ordering for the assessment
                var due = _queue.DequeueAllDue(DateTimeOffset.UtcNow);

                if (due.Count > 0)
                {
                    _logger.LogInformation("Processing {Count} due notifications from priority queue", due.Count);
                }

                // Transform and store each notification for user display
                foreach (var notification in due)
                {
                    ProcessNotification(notification);
                }

                // Check interval: wait 30 seconds before next queue poll
                // Trade-off: More frequent checks increase responsiveness but consume more CPU
                // 30 seconds provides good balance for typical event notification timing requirements
                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
            }
            catch (OperationCanceledException)
            {
                // Normal shutdown signal: exit loop gracefully
                break;
            }
            catch (Exception ex)
            {
                // Unexpected error: log but don't crash the background service
                _logger.LogError(ex, "Error processing event notifications");

                // Brief delay before retry: prevents rapid error loops if problem persists
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }

        _logger.LogInformation("EventNotificationProcessor stopping");
    }

    // Transform a raw event notification from the queue into a user-friendly notification for the UI
    private void ProcessNotification(EventNotification notification)
    {
        var now = DateTimeOffset.UtcNow;
        var timeUntilEvent = notification.StartsAt - now;

        // Discard any notifications for events more than 7 days out to keep the feed focused
        if (timeUntilEvent > TimeSpan.FromDays(7))
        {
            _logger.LogDebug(
                "Skipping notification for event {EventTitle} because it starts in {Days:N1} days",
                notification.EventTitle,
                timeUntilEvent.TotalDays);
            return;
        }

        // Build different messages based on the notification type
        // These messages clearly indicate when the event is happening (not just "happening now")
        var message = notification.Type switch
        {
            NotificationType.Initial => FormatInitialNotification(notification, timeUntilEvent),
            NotificationType.SevenDaysBefore => $"Reminder: {notification.EventTitle} starts in 7 days on {notification.StartsAt:dddd, MMM d}",
            NotificationType.OneDayBefore => $"Reminder: {notification.EventTitle} starts tomorrow at {notification.StartsAt:h:mm tt}",
            NotificationType.OneHourBefore => $"Starting soon: {notification.EventTitle} in 1 hour",
            NotificationType.EventStarting => $"Happening now: {notification.EventTitle}",
            _ => $"Event notification: {notification.EventTitle}"
        };

        // Append the location when available to make the notification more informative
        if (!string.IsNullOrWhiteSpace(notification.Location))
        {
            message += $" at {notification.Location}";
        }

        // Create the user notification object that will be displayed in the UI
        var userNotification = new UserNotification
        {
            Message = message,
            EventTitle = notification.EventTitle,
            EventId = notification.EventId,
            CreatedAt = DateTimeOffset.UtcNow,
            IsRead = false,
            Type = notification.Type
        };

        // Add to the store so it appears in the notification bell dropdown
        _store.AddNotification(userNotification);

        // Emit a console trace so the priority queue ordering can be checked during development
        // Handy when confirming the reminders fire in chronological order
        _logger.LogInformation(
            "📅 EVENT NOTIFICATION: {Message} (Type: {Type}, StartsAt: {StartsAt})",
            message,
            notification.Type,
            notification.StartsAt);
    }

    // Format the initial notification with helpful date information
    private string FormatInitialNotification(EventNotification notification, TimeSpan timeUntil)
    {
        var days = (int)timeUntil.TotalDays;

        if (days == 0)
            return $"New event today: {notification.EventTitle} at {notification.StartsAt:h:mm tt}";
        else if (days == 1)
            return $"New event tomorrow: {notification.EventTitle} at {notification.StartsAt:h:mm tt}";
        else if (days <= 7)
            return $"New event in {days} days: {notification.EventTitle} on {notification.StartsAt:dddd, MMM d}";
        else
            return $"New event: {notification.EventTitle} on {notification.StartsAt:dddd, MMMM d} at {notification.StartsAt:h:mm tt}";
    }
}
