using CivicConnect.Services.Abstractions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace CivicConnect.Infrastructure.InMemory;

// Background worker that processes queued issue IDs and updates progress (0..100).
// Uses the store's async signal to avoid polling.

public sealed class WorkQueueProcessor : BackgroundService
{
    private readonly IssueMemoryStore _store;
    private readonly IIssueService _issues;
    private readonly ILogger<WorkQueueProcessor>? _logger;

    public WorkQueueProcessor(IssueMemoryStore store, IIssueService issues, ILogger<WorkQueueProcessor>? logger = null)
    {
        _store = store;
        _issues = issues;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger?.LogInformation("WorkQueueProcessor started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                // Wait until there's work
                await _store.WaitForWorkAsync(stoppingToken).ConfigureAwait(false);

                // Drain the queue (there may be multiple signals enqueued)
                while (_store.TryDequeue(out var id))
                {
                    await ProcessOneAsync(id, stoppingToken).ConfigureAwait(false);
                }
            }
            catch (OperationCanceledException)
            {
                // normal on shutdown
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Unexpected error in WorkQueueProcessor loop");
                // brief backoff to avoid tight error loop
                try { await Task.Delay(500, stoppingToken); } catch { /* ignore */ }
            }
        }

        _logger?.LogInformation("WorkQueueProcessor stopping");
    }

    // Simulates progressive issue resolution work for demonstration purposes.
    // Simulation parameters:
    // - 10 steps: Represents distinct phases of work (investigation, planning, implementation, review, etc.)
    // - 150ms per step: Each step takes 150 milliseconds (total: ~1.5 seconds per issue)
    // - Total time: 10 × 150ms = 1500ms = 1.5 seconds to fully resolve an issue
    //
    // Progress updates:
    // Each step updates the issue's progress percentage: 10%, 20%, 30%... 100%
    // These updates are visible in the admin interface, demonstrating incremental progress tracking.
    //
    // Rationale for timing:
    // 1.5 seconds provides enough time to observe progress without making demonstrations tediously slow.
    // Real-world issue resolution would take hours/days, but simulation needs to be observable quickly.
    //
    // Cancellation support:
    // ThrowIfCancellationRequested() allows graceful shutdown during application stop without waiting for full completion.
    private async Task ProcessOneAsync(Guid id, CancellationToken ct)
    {
        _logger?.LogDebug("Processing issue {Id}", id);

        // Simulate 10 progressive work steps, each taking 150ms (~1.5 seconds total)
        const int steps = 10;
        for (int s = 1; s <= steps; s++)
        {
            ct.ThrowIfCancellationRequested();
            // Calculate cumulative progress percentage for this step
            var pct = (int)Math.Round(s * (100.0 / steps));
            await _issues.SetProgressAsync(id, pct, ct).ConfigureAwait(false);
            // Delay to simulate work time for this step
            await Task.Delay(150, ct).ConfigureAwait(false);
        }

        _logger?.LogDebug("Completed processing {Id}", id);
    }
}
