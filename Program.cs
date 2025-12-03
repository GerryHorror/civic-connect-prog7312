using CivicConnect.Infrastructure.Data;
using CivicConnect.Infrastructure.InMemory;
using CivicConnect.Services;
using CivicConnect.Services.Abstractions;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<CivicConnectDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSingleton<IssueMemoryStore>();
builder.Services.AddSingleton<IIssueRepository, IssueRepository>();
builder.Services.AddSingleton<IArchivedIssueService, ArchivedIssueService>();
builder.Services.AddSingleton<IIssueService, IssueService>();
builder.Services.AddSingleton<ServiceRequestMemoryStore>();
builder.Services.AddSingleton<IServiceRequestRepository, ServiceRequestRepository>();
builder.Services.AddScoped<IServiceRequestService, ServiceRequestService>();
builder.Services.AddScoped<IAdminIssuesPageService, AdminIssuesPageService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<UserMemoryStore>();
builder.Services.AddSingleton<IUserRepository, UserRepository>();
builder.Services.AddSingleton<IAuthService, AuthService>();
builder.Services.AddScoped<IAccountFlowService, AccountFlowService>();
builder.Services.AddScoped<IAdminIssueFlowService, AdminIssueFlowService>();
builder.Services.AddScoped<IIssuesFlowService, IssuesFlowService>();

// Event notification priority queue (Singleton)
// Lifetime: Singleton ensures a single shared queue instance across the entire application.
// Rationale: The priority queue maintains in-memory state (scheduled notifications) that must
//            be consistent across all requests. Multiple instances would create separate queues
//            leading to duplicate or missing notifications.
// Thread-safety: Uses internal locking to support concurrent access from web requests and background service.
builder.Services.AddSingleton<EventNotificationQueue>();
builder.Services.AddSingleton<EventRecommendationService>();

// User notification store (Singleton)
// Lifetime: Singleton maintains shared notification state visible to all users across requests.
// Rationale: Stores notifications displayed in the UI bell icon dropdown. Singleton ensures
//            notifications persist between requests and all users see the same notification feed.
// Thread-safety: Uses internal locking for concurrent read/write operations.
builder.Services.AddSingleton<UserNotificationStore>();

// Background notification processor (Hosted Service)
// Lifetime: Registered as HostedService, runs continuously from application startup to shutdown.
// Purpose: Consumes from EventNotificationQueue every 30 seconds, transforms due notifications
//          into user-facing messages, and stores them in UserNotificationStore.
// This demonstrates the priority queue actively processing events in chronological order.
builder.Services.AddHostedService<EventNotificationProcessor>();

// WorkQueueProcessor disabled - issues now require manual review by markers
// Issues should not auto-resolve; markers need to review and update status manually
// builder.Services.AddHostedService<WorkQueueProcessor>();

builder.Services.AddScoped<IEventRepository, EventRepository>();
builder.Services.AddScoped<IEventService, EventService>();

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Denied";
    });

builder.Services.AddAuthorization();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    var dbContext = scope.ServiceProvider.GetRequiredService<CivicConnectDbContext>();

    try
    {
        await dbContext.Database.MigrateAsync();

        var users = scope.ServiceProvider.GetRequiredService<IUserRepository>();
        var issues = scope.ServiceProvider.GetRequiredService<IIssueService>();
        await SeedData.InitialiseAsync(users, issues);
        var serviceRequestRepo = scope.ServiceProvider.GetRequiredService<IServiceRequestRepository>();
        var issueRepo = scope.ServiceProvider.GetRequiredService<IIssueRepository>();
        await ServiceRequestSeed.EnsureSeededAsync(serviceRequestRepo, issueRepo, users);

        // Seed events and populate the priority queue at startup
        // This ensures there are events in the queue for the background processor to consume
        // Important for demonstrating the priority queue actually works for the POE
        var eventRepo = scope.ServiceProvider.GetRequiredService<IEventRepository>();
        var notificationQueue = scope.ServiceProvider.GetRequiredService<EventNotificationQueue>();
        await EventSeeder.SeedAsync(eventRepo, notificationQueue);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Failed to apply migrations or seed data. Ensure the SQL Server database is available.");
        throw;
    }
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
