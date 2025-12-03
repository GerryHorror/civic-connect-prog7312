using CivicConnect.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CivicConnect.Controllers;

// API endpoints for the notification system
// These get called by the JavaScript in the layout to fetch and update notifications
[Authorize]
public class NotificationsController : Controller
{
    private readonly UserNotificationStore _store;

    public NotificationsController(UserNotificationStore store)
    {
        _store = store;
    }

    // Fetch recent notifications for the dropdown
    // The JavaScript calls this on page load and every 30 seconds to keep the bell icon up to date
    // Returns both the notifications and the unread count for the badge
    [HttpGet]
    public IActionResult Recent(int count = 10)
    {
        var notifications = _store.GetRecent(count);
        var unreadCount = _store.GetUnreadCount();

        // Return as JSON so the JavaScript can easily parse and display it
        return Json(new
        {
            notifications = notifications.Select(n => new
            {
                id = n.Id,
                message = n.Message,
                eventTitle = n.EventTitle,
                eventId = n.EventId,
                createdAt = n.CreatedAt,
                isRead = n.IsRead,
                type = n.Type.ToString()
            }),
            unreadCount
        });
    }

    // Mark a single notification as read when user clicks on it
    // Returns success boolean so JavaScript knows if the operation worked
    [HttpPost]
    public IActionResult MarkAsRead(Guid id)
    {
        var success = _store.MarkAsRead(id);
        return Json(new { success });
    }

    // Mark all notifications as read at once
    // Called when user clicks "Mark all read" button in the dropdown
    [HttpPost]
    public IActionResult MarkAllAsRead()
    {
        var count = _store.MarkAllAsRead();
        return Json(new { success = true, count });
    }

    // Optional full-page view of notifications
    // Not currently used, but could create a dedicated notifications page later if needed
    public IActionResult Index()
    {
        var notifications = _store.GetRecent(50);
        return View(notifications);
    }
}
