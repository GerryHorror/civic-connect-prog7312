using System;
using System.Collections.Generic;
using System.Linq;
using CivicConnect.Algorithms.Graphs;
using CivicConnect.Algorithms.Heaps;
using CivicConnect.Algorithms.Trees;
using CivicConnect.Mapping;
using CivicConnect.Models.Domain;
using CivicConnect.Models.ViewModels.ServiceRequests;
using CivicConnect.Services.Abstractions;

namespace CivicConnect.Services;

// Service for managing service requests with BST sorting, heap prioritisation, and graph-based workflow tracking
// Orchestrates algorithmic operations whilst keeping controllers and views thin
public sealed class ServiceRequestService : IServiceRequestService
{
    private readonly IServiceRequestRepository _repository;

    public ServiceRequestService(IServiceRequestRepository repository)
    {
        _repository = repository;
    }

    // Retrieves service request list with BST chronological sorting and heap priority ranking
    // Applies optional filtering by category and status
    public async Task<ServiceRequestListVm> GetListAsync(string userName, bool isAdmin, string? categoryFilter, string? statusFilter, CancellationToken ct)
    {
        var items = isAdmin
            ? await _repository.ListAsync(ct)
            : await _repository.ListByUserAsync(userName, ct);

        var bst = new ServiceRequestBinarySearchTree();
        foreach (var request in items)
        {
            bst.Insert(request);
        }

        var sorted = bst.InOrderTraversal().ToList();

        if (!string.IsNullOrWhiteSpace(categoryFilter) &&
            Enum.TryParse<Category>(categoryFilter, out var filterCategory))
        {
            sorted = sorted.Where(r => r.Category == filterCategory).ToList();
        }

        if (!string.IsNullOrWhiteSpace(statusFilter))
        {
            // Status filter parsing: Convert user-provided display string back to enum value.
            // Challenge: User input is display string (e.g., "In Progress"), but we need enum (ServiceRequestStatus.InProgress)
            // Solution: Iterate all enum values, convert each to display string, find case-insensitive match
            // Fallback behaviour: If statusFilter doesn't match any enum (typo, invalid value, etc.),
            //                     matchingStatus remains default(ServiceRequestStatus) = 0 = ServiceRequestStatus.New
            //                     This gracefully handles invalid input by defaulting to showing "New" status items
            // Fragility: Depends on ToDisplayString() format staying stable. If display format changes,
            //            existing bookmarks/URLs with status filters break.
            // Example: statusFilter="in progress" → finds ServiceRequestStatus.InProgress → filters to InProgress items
            var matchingStatus = Enum.GetValues<ServiceRequestStatus>()
                .FirstOrDefault(s => s.ToDisplayString().Equals(statusFilter, StringComparison.OrdinalIgnoreCase));

            if (matchingStatus != default)
            {
                sorted = sorted.Where(r => r.Status == matchingStatus).ToList();
            }
        }

        // Use min-heap to demonstrate priority-based ordering for service requests.
        // Min-heap extracts items in ascending priority order (lowest priority first).
        // This allows the UI to display requests from least to most urgent, demonstrating
        // how a binary heap maintains efficient priority ordering through O(log n) operations.
        var heap = new BinaryHeap<ServiceRequest>((a, b) => a.PriorityLevel.CompareTo(b.PriorityLevel));
        foreach (var request in sorted)
        {
            heap.Insert(request);
        }
        // Reheapify ensures heap property is maintained after all insertions
        heap.Reheapify();

        // DrainInOrder() extracts all items in sorted priority order without modifying original heap
        var ranked = heap.DrainInOrder().ToList();

        // Map priority levels (1-5 numeric scale) to human-readable labels and add heap ranking.
        // Priority level mapping:
        // - 5: Critical (immediate safety hazards, infrastructure failures)
        // - 4: High (significant problems requiring urgent attention)
        // - 3: Medium (standard concerns needing timely resolution)
        // - 2: Low (minor inconveniences with flexible timelines)
        // - 1: Minimal (cosmetic issues or suggestions)
        // The heap rank shows the extraction order, demonstrating priority queue behaviour.
        var listItems = ranked.Select((request, index) =>
        {
            var label = request.PriorityLevel switch
            {
                >= 5 => "Critical",
                4 => "High",
                3 => "Medium",
                2 => "Low",
                _ => "Minimal"
            };

            var statusText = request.Status.ToDisplayString();
            var explanation = $"Heap rank {index + 1} based on priority score {request.PriorityLevel}";
            return request.ToVm(label, statusText, explanation);
        }).ToList();

        var summary = ranked.Count > 0 ? string.Join(" → ", ranked.Select(r => r.ReferenceCode)) : "No requests";

        return new ServiceRequestListVm
        {
            CitizenName = userName,
            Requests = listItems,
            AvailableCategories = Enum.GetNames<Category>(),
            AvailableStatuses = Enum.GetValues<ServiceRequestStatus>().Select(s => s.ToDisplayString()).ToArray(),
            SelectedCategory = categoryFilter ?? string.Empty,
            SelectedStatus = statusFilter ?? string.Empty,
            TreeTraversalSummary = summary
        };
    }

    // Retrieves detailed information for a specific service request including complete history timeline
    public async Task<ServiceRequestDetailVm?> GetDetailsAsync(Guid id, CancellationToken ct)
    {
        var request = await _repository.GetAsync(id, ct);
        if (request is null) return null;

        var priorityLabel = request.PriorityLevel switch
        {
            >= 5 => "Critical",
            4 => "High",
            3 => "Medium",
            2 => "Low",
            _ => "Minimal"
        };

        return new ServiceRequestDetailVm
        {
            RequestId = request.RequestId,
            ReferenceCode = request.ReferenceCode,
            CitizenName = request.CitizenName,
            Category = request.Category.ToString(),
            Description = request.Description,
            PriorityLabel = priorityLabel,
            Status = request.Status.ToDisplayString(),
            DateCreated = request.DateCreated,
            History = request.History.Select(h => new ServiceRequestHistoryVm
            {
                Timestamp = h.Timestamp,
                Status = h.Status.ToDisplayString(),
                Note = h.Note
            }).ToList()
        };
    }

    // Generates workflow tracking view with BFS traversal route and MST edges for a service request
    // Demonstrates graph algorithms by showing progression path and optimal workflow structure
    public async Task<ServiceRequestTrackVm?> TrackAsync(Guid id, CancellationToken ct)
    {
        var request = await _repository.GetAsync(id, ct);
        if (request is null) return null;

        var workflowGraph = BuildWorkflowGraph();
        var traversal = GraphTraversal.BreadthFirst(workflowGraph, request.Status.ToDisplayString());

        var optimization = await BuildOptimizationGraphAsync(request, ct);
        var mstEdgesRaw = optimization.GraphNodes >= 2
            ? MinimumSpanningTree.Kruskal(optimization.Graph)
            : Array.Empty<(string From, string To, int Weight)>();
        var mstEdges = mstEdgesRaw.Select(e =>
        {
            var from = optimization.Labels.TryGetValue(e.From, out var fromLabel) ? fromLabel : e.From;
            var to = optimization.Labels.TryGetValue(e.To, out var toLabel) ? toLabel : e.To;
            return $"{from} ↔ {to} (cost {e.Weight})";
        }).ToList();
        var totalCost = mstEdgesRaw.Sum(e => e.Weight);

        return new ServiceRequestTrackVm
        {
            RequestId = request.RequestId,
            ReferenceCode = request.ReferenceCode,
            CitizenName = request.CitizenName,
            CurrentStatus = request.Status.ToDisplayString(),
            TraversalRoute = traversal,
            MstEdges = mstEdges,
            OptimizationNodes = optimization.DisplayNodes,
            OptimizationTotalCost = totalCost,
            HeapPriorityExplanation = $"Priority level {request.PriorityLevel} influences processing order"
        };
    }

    // Gets top N priority service requests using binary heap for admin dashboard panel
    // Demonstrates heap-based priority queue in action with ranking
    public async Task<List<TopPriorityRequestVm>> GetTopPriorityAsync(int count, CancellationToken ct)
    {
        var items = await _repository.ListAsync(ct);

        // Build heap with priority-based comparator (higher priority first)
        var heap = new BinaryHeap<ServiceRequest>((a, b) => a.PriorityLevel.CompareTo(b.PriorityLevel));
        foreach (var request in items)
        {
            heap.Insert(request);
        }
        heap.Reheapify();

        // Extract top N from heap
        var topRequests = heap.DrainInOrder().Take(count).ToList();

        return topRequests.Select((request, index) =>
        {
            var label = request.PriorityLevel switch
            {
                >= 5 => "Critical",
                4 => "High",
                3 => "Medium",
                2 => "Low",
                _ => "Minimal"
            };

            return new TopPriorityRequestVm
            {
                RequestId = request.RequestId,
                ReferenceCode = request.ReferenceCode,
                Category = request.Category.ToString(),
                Status = request.Status.ToDisplayString(),
                PriorityLevel = request.PriorityLevel,
                PriorityLabel = label,
                HeapRank = index + 1,
                DateCreated = request.DateCreated
            };
        }).ToList();
    }

    private static Graph BuildWorkflowGraph()
    {
        var graph = new Graph();
        graph.AddEdge(ServiceRequestStatus.New.ToDisplayString(), ServiceRequestStatus.Received.ToDisplayString(), 1);
        graph.AddEdge(ServiceRequestStatus.Received.ToDisplayString(), ServiceRequestStatus.InProgress.ToDisplayString(), 2);
        graph.AddEdge(ServiceRequestStatus.InProgress.ToDisplayString(), ServiceRequestStatus.PendingReview.ToDisplayString(), 3);
        graph.AddEdge(ServiceRequestStatus.PendingReview.ToDisplayString(), ServiceRequestStatus.Resolved.ToDisplayString(), 1);
        graph.AddEdge(ServiceRequestStatus.Resolved.ToDisplayString(), ServiceRequestStatus.Archived.ToDisplayString(), 1);
        return graph;
    }

    // Builds a complete graph (all nodes connected to all others) for minimum spanning tree visualisation.
    // Selects up to 6 related service requests from the same category, prioritising:
    // 1. Temporal proximity to the anchor request (closer in time = more likely to be related)
    // 2. Similar priority levels (suggests similar urgency/resource needs)
    // This creates a connected graph where the MST shows optimal grouping for batch processing.
    // Edge weights represent "distance" between requests (lower weight = more similar, should be processed together).
    private async Task<OptimizationGraphSnapshot> BuildOptimizationGraphAsync(ServiceRequest anchor, CancellationToken ct)
    {
        var all = await _repository.ListAsync(ct);
        // Find similar requests: same category, ordered by time proximity and then priority
        var related = all
            .Where(r => r.Category == anchor.Category)
            .OrderBy(r => Math.Abs((r.DateCreated - anchor.DateCreated).TotalHours))
            .ThenBy(r => r.PriorityLevel)
            .Take(6)
            .ToList();

        // Ensure the anchor request is included in the graph
        if (related.All(r => r.RequestId != anchor.RequestId))
        {
            related.Insert(0, anchor);
        }

        var graph = new Graph();
        var labels = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var displayNodes = new List<string>();

        // Create display labels for each node in the graph
        foreach (var req in related)
        {
            var label = $"{req.ReferenceCode} · {req.CitizenName} · Priority {req.PriorityLevel}";
            labels[req.ReferenceCode] = label;
            displayNodes.Add(label);
        }

        // Build complete graph: connect every pair of nodes with weighted edges
        // This allows MST algorithm to select the most efficient connections
        for (var i = 0; i < related.Count; i++)
        {
            for (var j = i + 1; j < related.Count; j++)
            {
                var weight = CalculateOptimizationWeight(related[i], related[j]);
                graph.AddEdge(related[i].ReferenceCode, related[j].ReferenceCode, weight);
            }
        }

        return new OptimizationGraphSnapshot(graph, labels, displayNodes);
    }

    // Calculates edge weight representing "distance" between two service requests.
    // Lower weight = more similar requests that should be grouped together for efficiency.
    // Weight formula: Max(1, priorityGap × 2 + timeCost)
    // Components:
    // - priorityGap × 2: Difference in priority levels, weighted heavily (multiplier of 2)
    //   Rationale: Grouping different priorities (e.g., Critical with Low) is inefficient
    //   because they require different response speeds and resource allocation
    // - timeCost: Temporal distance in 6-hour blocks (timeGapHours / 6)
    //   Rationale: Requests submitted close together are more likely to be related
    //   The 6-hour window represents a typical work shift or response batch window
    // - Max(1, ...): Ensures minimum weight of 1 (prevents zero-weight edges)
    // Example: Two priority-5 requests submitted 3 hours apart:
    //   priorityGap = 0, timeCost = 1, weight = Max(1, 0×2 + 1) = 1 (very similar, should group)
    // Example: Priority-5 and priority-2 requests submitted 36 hours apart:
    //   priorityGap = 3, timeCost = 6, weight = Max(1, 3×2 + 6) = 12 (very different, avoid grouping)
    private static int CalculateOptimizationWeight(ServiceRequest a, ServiceRequest b)
    {
        var priorityGap = Math.Abs(a.PriorityLevel - b.PriorityLevel);
        var timeGapHours = Math.Abs((a.DateCreated - b.DateCreated).TotalHours);
        var timeCost = (int)Math.Max(1, Math.Round(timeGapHours / 6.0, MidpointRounding.AwayFromZero));
        return Math.Max(1, priorityGap * 2 + timeCost);
    }

    private sealed record OptimizationGraphSnapshot(Graph Graph, Dictionary<string, string> Labels, List<string> DisplayNodes)
    {
        public int GraphNodes => Labels.Count;
    }
}
