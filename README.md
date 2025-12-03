# CivicConnect

## Overview

**CivicConnect** is an ASP.NET Core MVC app for reporting local issues (potholes, water leaks, street lights, etc.) and tracking resolution. Part 1 focused on **data structures & algorithms** with in-memory storage, whilst Part 2 introduces **database persistence** with Entity Framework Core for events management, demonstrating a hybrid architecture combining custom algorithms with modern data access patterns.

### Languages and Frameworks
<p align="left">
<a href="#"><img alt="C#" src="https://img.shields.io/badge/c%23-%23239120.svg?style=for-the-badge&logo=c-sharp&logoColor=white"></a>
<a href="#"><img alt="ASP.NET Core MVC" src="https://img.shields.io/badge/ASP.NET%20Core%20MVC-%235C2D91.svg?style=for-the-badge&logo=.net&logoColor=white"></a>
<a href="#"><img alt="HTML5" src="https://img.shields.io/badge/html5-%23E34F26.svg?style=for-the-badge&logo=html5&logoColor=white"></a>
<a href="#"><img alt="CSS3" src="https://img.shields.io/badge/css3-%231572B6.svg?style=for-the-badge&logo=css3&logoColor=white"></a>
<a href="#"><img alt="JavaScript" src="https://img.shields.io/badge/javascript-%23F7DF1E.svg?style=for-the-badge&logo=javascript&logoColor=black"></a>
</p>

### Libraries and Tools
<p align="left">
<a href="#"><img alt="Bootstrap" src="https://img.shields.io/badge/bootstrap-%237952B3.svg?style=for-the-badge&logo=bootstrap&logoColor=white"></a>
<a href="#"><img alt="Cookie Auth" src="https://img.shields.io/badge/Auth-Cookies-0d6efd?style=for-the-badge"></a>
<a href="#"><img alt="Entity Framework Core" src="https://img.shields.io/badge/EF%20Core-%235C2D91.svg?style=for-the-badge&logo=.net&logoColor=white"></a>
<a href="#"><img alt="SQL Server" src="https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white"></a>
<a href="#"><img alt="Algorithms" src="https://img.shields.io/badge/Algorithms-BST%20%2B%20AVL%20%2B%20Heap%20%2B%20Graph%20%2B%20MST-success?style=for-the-badge"></a>
</p>

### IDE/Editors
<p align="left">
<a href="#"><img alt="Visual Studio" src="https://img.shields.io/badge/Visual%20Studio-%235C2D91.svg?style=for-the-badge&logo=visual-studio&logoColor=white"></a>
</p>

---

## 🚀 Getting Started

### Prerequisites
- 🖥 **Visual Studio 2022**
- ⚙️ **.NET 8 SDK**
- 💾 **SQL Server LocalDB** (included with Visual Studio)
- 🌐 In-memory stores for issues/users + database for events

---

### Setup

```bash
git clone https://github.com/VCCT-PROG7312-2025-G1/gerard-st10046280-civic-connect-prog7312-part3.git
cd CivicConnect
```

**Database Setup:**
1. Open Visual Studio and launch **Package Manager Console** (Tools → NuGet Package Manager → Package Manager Console)
2. Apply the included migrations to create the database:
   ```powershell
   Update-Database
   ```
   > Note: The app now runs `Database.Migrate()` at startup, so it will auto-create the database if you skip this step. Running it manually is still useful to catch SQL connectivity issues early.
3. The database will be automatically seeded with 23 Cape Town municipal events on first run

**Build & Run (Visual Studio):**
1. Open `CivicConnect.sln`
2. Build (F6)
3. Run (F5)

**Build & Run (CLI):**
```bash
dotnet restore
dotnet build
# Optional: dotnet ef database update  # Startup now applies migrations automatically
dotnet run --project CivicConnect
```

> Tip: If you start the app while already signed in, the cookie persists across runs. Use **Logout**, a private window, or the login guard to test fresh logins.

---

## 🧪 Dummy data (SeedData.cs)

All demo accounts use the shared password **`Pass@123`**.

| Role   | Username |
|--------|----------|
| Admin  | `admin`  |
| User   | `Aaliyah` |
| User   | `BenC` |
| User   | `ChloeD` |
| User   | `DavidF` |
| User   | `EmilyG` |
| User   | `FatimaH` |
| User   | `GarethJ` |
| User   | `HannahK` |
| User   | `IsaacL` |
| User   | `JabuN` |

---

> **User/Issue Seeding**: Generates **2–5 random issues per user** so "My Issues" and the Admin dashboard aren't empty on first run.
>
> **Event Seeding**: Automatically populates the database with **23 realistic Cape Town municipal events** (clean-ups, workshops, public meetings, training programmes, etc.) on startup if the events table is empty.
>
> **Service Request Mirroring**: `ServiceRequestSeed` now mirrors every seeded issue into the Service Request store so Part 3's algorithms always reflect exactly what you see under **My Issues**.

## 👥 Roles & Features

### Citizens (authenticated)
- **Report an Issue** (location, category, description, optional file: PNG/JPEG/PDF ≤ 5 MB).
- **My Issues** with quick filters (search + status) and clear **Resolution** status (New → … → Resolved).
- **Service Request Status (Part 3)**: Track previously submitted municipal service requests with ID search, status history, and traversal/MST outputs for marking.
- **Local Events & Announcements** (Part 2): Browse upcoming and recent municipal events with search by category/date, personalised recommendations based on search history.
- **Compact landing page** with brand-matched palette and subtle hover effects.

### Admin
- **Issues (Admin)**: list is sorted by **custom algorithms** (Bubble / Insertion / Selection) over a linked structure; filter by category and status (all 6 workflow states); live **AJAX** bidirectional status-progress synchronisation with toast notifications and loading states. Progress slider auto-updates when status changes, and status dropdown auto-updates when progress changes—no page reload required.
- **Events**: full CRUD management with database persistence, optional image uploads (5MB max), upcoming/recent event lists with thumbnails, and automatic seeding with 23 realistic Cape Town municipal events.

### Navbar (role-aware)
- **Citizens/Guests:** Home · My Issues · Create · Events (Part 2)
- **Admins:** Issues (Admin) · Events (Admin CRUD)
- Brand link routes to the correct home based on role.

---

## 🧠 Data Structures & Algorithms (module focus)

### Part 1: Issue Reporting (Custom Algorithms)
- **DataStructures/**
  - `LinkedListHelpers.cs` - helpers for iterating and mapping custom linked structures.
- **Algorithms/Sorting/**
  - `ISorter.cs` - sorting contract.
  - `BubbleSorter.cs`, `InsertionSorter.cs`, `SelectionSorter.cs` - algorithm implementations used in the Admin list.
- **Algorithms/Heaps/**
  - `BinaryHeap.cs` - generic priority heap (used in Part 3 Service Request Status).
- **Algorithms/Trees/**
  - `AvlTree.cs` - self-balancing BST with rotations (Part 3 alternative).
  - `ServiceRequestBinarySearchTree.cs` - standard BST for chronological sorting (Part 3).

> Sorting is **actually used** in production code (Admin Issues view), driven by `SortOptionsVm` (algorithm + key + direction) and applied in the page service.

### Part 2: Local Events & Announcements (Advanced Data Structures)

#### **Queues & Priority Queues** (`Services/EventNotificationQueue.cs`)
- **PriorityQueue<EventNotification, DateTimeOffset>** (line 14) - Manages event reminder notifications by priority
  - Earlier notifications get processed first (7 days before, 1 day before, 1 hour before, event start)
  - Automatically maintains chronological ordering for efficient reminder scheduling
  - Used for: Multi-stage event notification system
- **Queue<string>** in `EventRecommendationService.cs` (line 135) - FIFO search keyword history
  - Maintains up to 25 recent search terms per user
  - Automatically dequeues oldest when limit exceeded

#### **Hash Tables & Dictionaries** (`Services/EventService.cs`, `EventRecommendationService.cs`)
- **ConcurrentDictionary<string, UserSearchProfile>** (line 13) - Thread-safe user profile storage
  - Enables safe concurrent access from multiple requests
  - Tracks personalised search patterns per user
- **Dictionary<string, List<AdminEvent>>** (line 36) - Category-based event organisation
  - Fast O(1) lookup by category name
  - Powers category filtering in Events page
- **Dictionary<Guid, string>** (line 37) - Event ID to category mapping
  - Enables quick category lookup for any event
- **Dictionary<string, int>** in `UserSearchProfile.CategoryScores` (line 132) - Preference scoring
  - Tracks how often users interact with each category
  - Powers the recommendation algorithm

#### **Sorted Dictionaries** (`Services/EventService.cs`, `Controllers/EventsController.cs`)
- **SortedDictionary<DateOnly, List<AdminEvent>>** (line 35) - Chronological event organisation
  - Automatically maintains events in date order
  - Enables efficient "diary-style" display without re-sorting

### Part 3: Service Request Status (BST + Heap + Graph/MST)
- **Algorithms/Trees/ServiceRequestBinarySearchTree.cs** – indexes service requests chronologically and feeds the traversal summary displayed on the Index view.
- **Algorithms/Heaps/BinaryHeap.cs** – prioritises requests by urgency; each list row shows the heap rank + priority explanation for deterministic marking.
- **Algorithms/Graphs/Graph.cs & GraphTraversal.cs** – models workflow transitions (`New → Received → InProgress → PendingReview → Resolved → Archived`) and exposes BFS routes on the Track page.
- **Algorithms/Graphs/MinimumSpanningTree.cs** – runs a Kruskal MST over the workflow graph and renders the optimised edges per request track.
- **Services/ServiceRequestService.cs** – orchestrates the BST/heap/graph outputs while keeping controllers/view logic slim.
- **Services/ServiceRequestSeed.cs** – backfills service requests straight from the issue store so Part 3 always mirrors "My Issues" and stays testable without extra input.

---

## 📊 Part 3: Service Request Status - Detailed Documentation

### How to Compile, Run, and Test Part 3 Features

**Prerequisites:**
- Complete the standard setup steps above (Visual Studio 2022, .NET 8 SDK, SQL Server LocalDB)
- Database setup is optional for Part 3 (service requests use in-memory storage)

**Running Part 3:**
1. Build the project: `dotnet build` or **F6** in Visual Studio
2. Run the project: `dotnet run` or **F5** in Visual Studio
3. Log in with any user account (e.g., `admin` / `Pass@123`)
4. Navigate to **Service Request Status** from the navbar or home tile

**Testing Part 3 Features:**

| Feature | How to Test | Expected Output |
|---------|-------------|-----------------|
| **BST Chronological Sort** | Open Service Request Status page | See "Tree Traversal" chip at top showing request sequence |
| **Heap Priority Ranking** | Observe request cards on Index page | Each card shows "Heap rank X based on priority score Y" |
| **Category/Status Filters** | Use dropdown filters and click "Apply" | List updates to show only matching requests |
| **BFS Workflow Traversal** | Click "Track" on any request | See "BFS Traversal Route" showing visited workflow nodes |
| **Kruskal MST** | View same Track page | See "Minimum Spanning Tree Edges" section with optimised workflow connections |
| **Request History Timeline** | Click "Details" on any request | See complete audit trail with timestamps |

**Verification Outputs:**
All algorithmic outputs are displayed directly in the UI - no console logging required.

---

### Data Structure Implementations & Complexity Analysis

#### 1. Binary Search Tree (ServiceRequestBinarySearchTree.cs)

**Purpose:** Chronologically sort service requests by creation date for display and further processing.

**Implementation Details:**
- Node structure stores `ServiceRequest` with `DateCreated` as the key
- Recursive insertion comparing timestamps
- In-order traversal produces chronologically sorted sequence

**Time Complexity:**
- Insert: **O(log n)** average, **O(n)** worst case (unbalanced)
- In-order traversal: **O(n)**
- Overall sorting: **O(n log n)** average

**Space Complexity:** **O(n)** for tree nodes + recursion stack

**Why This Structure:**
Natural fit for chronological sorting where in-order traversal automatically produces sorted output. Demonstrates tree insertion and traversal algorithms required for module assessment.

**Real Usage:**
```csharp
// ServiceRequestService.cs
var tree = new ServiceRequestBinarySearchTree();
foreach (var req in requests) tree.Insert(req);
var sortedRequests = tree.TraverseInOrder();
```

---

#### 1a. AVL Tree (AvlTree.cs)

**Purpose:** Self-balancing BST alternative providing guaranteed O(log n) operations for service request indexing.

**Implementation Details:**
- Height-balanced binary search tree with rotation operations
- Automatic rebalancing after insertions via left/right rotations
- Balance factor maintained at each node (-1, 0, or +1)
- Generic implementation supporting any comparable type

**Time Complexity:**
- Insert: **O(log n)** guaranteed (vs O(n) worst case for standard BST)
- Search: **O(log n)** guaranteed
- Traversal: **O(n)**
- Height: **O(log n)** guaranteed

**Space Complexity:** **O(n)** for tree nodes

**Why This Structure:**
Provides guaranteed logarithmic performance regardless of insertion order, unlike standard BST which can degrade to O(n). Demonstrates advanced tree balancing algorithms with rotation operations (left-rotate, right-rotate, left-right, right-left).

**Usage Note:**
Available as an alternative to `ServiceRequestBinarySearchTree` when insertion order cannot be controlled and guaranteed O(log n) performance is required. Demonstrates mastery of self-balancing tree structures.

---

#### 2. Binary Heap (BinaryHeap.cs)

**Purpose:** Dynamically rank service requests by priority level, ensuring highest-priority requests appear first.

**Implementation Details:**
- Generic min-heap using `List<T>` as backing array
- Custom comparison function for priority ordering
- `HeapifyUp()` after insertion, `HeapifyDown()` after extraction

**Time Complexity:**
- Insert: **O(log n)**
- Extract minimum: **O(log n)**
- Drain all elements: **O(n log n)**

**Space Complexity:** **O(n)** for backing array

**Why This Structure:**
Efficient priority-based ordering without full sorting overhead. Each request gets deterministic "heap rank" for marking purposes.

**Real Usage:**
```csharp
// ServiceRequestService.cs
var heap = new BinaryHeap<ServiceRequest>((a, b) =>
    b.PriorityLevel.CompareTo(a.PriorityLevel));
foreach (var req in sortedRequests) heap.Insert(req);
var ranked = heap.DrainInOrder();
```

---

#### 3. Graph (Graph.cs)

**Purpose:** Model municipal service request workflow as directed graph with weighted edges.

**Implementation Details:**
- Adjacency list: `Dictionary<string, List<(string To, int Weight)>>`
- Nodes represent workflow states (New, Received, InProgress, etc.)
- Edges represent permitted transitions with weights

**Time Complexity:**
- Add vertex/edge: **O(1)**
- Build workflow graph (6 nodes, ~10 edges): **O(V + E)** = **O(1)** constant

**Space Complexity:** **O(V + E)** = **O(1)** constant for fixed workflow

**Why This Structure:**
Workflow states naturally form directed graph (finite state machine). Adjacency list efficiently represents sparse graphs and supports both BFS and MST algorithms.

**Real Usage:**
```csharp
// ServiceRequestService.cs
var graph = new Graph();
graph.AddVertex("New");
graph.AddVertex("Received");
graph.AddEdge("New", "Received", 1);
```

---

#### 4. Breadth-First Search (GraphTraversal.cs)

**Purpose:** Show workflow progression path from current status, visiting nodes level-by-level.

**Implementation Details:**
- Classic BFS using `Queue<string>` for visitation order
- `HashSet<string>` prevents revisiting nodes
- Returns ordered list of visited node names

**Time Complexity:** **O(V + E)** = **O(1)** constant for fixed workflow

**Space Complexity:** **O(V)** for queue + visited set

**Why This Algorithm:**
BFS shows "shortest path" through workflow states (fewest transitions). Demonstrates queue-based graph traversal required for assessment.

**Real Usage:**
```csharp
// ServiceRequestService.cs
var route = GraphTraversal.BreadthFirst(graph, currentStatus);
// Returns: ["InProgress", "PendingReview", "Resolved", "Archived"]
```

---

#### 5. Kruskal's MST (MinimumSpanningTree.cs)

**Purpose:** Find minimum-cost edges connecting all workflow states.

**Implementation Details:**
- Greedy edge selection (sort by weight, add if no cycle)
- Union-Find (Disjoint Set) for **O(α(n))** ≈ **O(1)** cycle detection
- Path compression optimisation in Union-Find

**Time Complexity:**
- Sort edges: **O(E log E)**
- Union-Find operations: **O(E × α(V))** ≈ **O(E)**
- Total: **O(E log E)**

**Space Complexity:** **O(V)** for Disjoint Set arrays

**Why This Algorithm:**
MST identifies most efficient workflow structure (minimum total transition cost). Demonstrates greedy approach and Union-Find data structure with path compression.

**Real Usage:**
```csharp
// ServiceRequestService.cs
var mstEdges = MinimumSpanningTree.Kruskal(graph);
// Returns: [("New", "Received", 1), ("Received", "InProgress", 2), ...]
```

---

### Testing & Verification

**Manual Verification Steps:**

1. **BST Sort**: Navigate to Index → observe "Tree Traversal" chip shows chronological order
2. **Heap Ranks**: Check cards show "Heap rank 1 based on priority score 5" (Critical first)
3. **BFS Traversal**: Click "Track" → see route from current status to end states
4. **MST Edges**: Same Track page → see minimum-weight edges connecting all states
5. **Filtering**: Apply filters → verify BST/heap recalculate for subset

**Expected Output Examples:**

Tree Traversal: `REQ-4A2B → REQ-7C8D → REQ-9E1F`

Heap Ranks: `Heap rank 1 based on priority score 5 (Critical)`

BFS Route: `InProgress → PendingReview → Resolved → Archived`

MST Edges: `New - Received (1)`, `Received - InProgress (2)`

---

  - Used for: Upcoming events grouped by date
- **SortedDictionary<DateOnly, IReadOnlyList<EventCardVm>>** (line 37) - View model presentation layer
  - Read-only wrapper prevents accidental mutation
  - Powers the date-grouped event display on Events page

#### **Sets** (`Services/EventNotificationQueue.cs`, `Controllers/EventsController.cs`)
- **HashSet<Guid>** (line 18) - Duplicate event notification prevention
  - O(1) lookup to check if event already has queued notifications
  - Prevents duplicate reminders for the same event
- **SortedSet<string>** in `EventsController.cs` (line 31) - Unique category filters
  - Automatically maintains alphabetically sorted category list
  - Case-insensitive comparison for consistent UX
- **HashSet<Guid>** in recommendation deduplication (line 85) - Prevents duplicate recommendations

#### **Recommendation Algorithm** (`Services/EventRecommendationService.cs`)
- **Pattern Analysis**: Tracks user search behaviour across sessions
  - Category preference scoring with Dictionary<string, int>
  - Recent keyword tracking with Queue<string> (max 25 items)
- **Ranking Algorithm**: Multi-stage personalised recommendations
  1. Rank categories by user interaction frequency (most viewed first)
  2. Match events to preferred categories
  3. Deduplicate with HashSet<Guid>
  4. Fill remaining slots with chronologically upcoming events
- **Endpoints**:
  - `POST /Events/RecordSearch` - Captures search telemetry and returns updated recommendations
  - `GET /Events/Recommendations` - Retrieves personalised event suggestions

> All Part 2 data structures are **actively used in production** for the Local Events & Announcements feature, not just placeholders. The recommendation engine provides personalised event suggestions based on real user search patterns.

---

## 🗂 Project Structure

```bash
CivicConnect/
├─ wwwroot/ # static assets (css, img, js, lib)
│ ├─ css/ # site styles + UI enhancements
│ │  ├─ admin-issues.css
│ │  ├─ service-requests.css # Part 3 styles
│ │  ├─ toast.css # notification system
│ │  ├─ button-enhancements.css # loading states, animations
│ │  ├─ form-enhancements.css # validation, character counters
│ │  ├─ empty-states.css # contextual empty state designs
│ │  └─ skeleton-loading.css # shimmer loading states
│ ├─ img/ # branding/media
│ ├─ js/ # page scripts + utilities
│ │  ├─ admin-issues.js # AJAX status-progress sync
│ │  ├─ toast.js # notification system
│ │  ├─ button-utils.js # button state management
│ │  └─ form-validator.js # real-time validation
│ └─ uploads/events/ # event image uploads
├─ Algorithms/
│ ├─ Heaps/
│ │  └─ BinaryHeap.cs # priority heap used in Service Request Status
│ ├─ Sorting/ # ISorter + Bubble/Insertion/Selection
│ ├─ Trees/
│ │  ├─ AvlTree.cs
│ │  └─ ServiceRequestBinarySearchTree.cs
│ └─ Graphs/ # Graph.cs, GraphTraversal.cs, MinimumSpanningTree.cs
├─ Controllers/
│ ├─ AccountController.cs # cookie login/register; role checks
│ ├─ AdminController.cs # Issues (Admin), Events (admin CRUD)
│ ├─ EventsController.cs # Events page, search, recommendations (Part 2)
│ ├─ HomeController.cs # landing page
│ ├─ IssuesController.cs # citizen: Create + Index (My Issues)
│ └─ NotificationsController.cs # notification endpoints
├─ DataStructures/
│ └─ LinkedListHelpers.cs # iteration helpers for custom lists
├─ Infrastructure/
│ ├─ Data/ # EF Core DbContext, repositories, and seeding
│ │ ├─ CivicConnectDbContext.cs
│ │ ├─ CivicConnectDbContextFactory.cs # design-time factory
│ │ ├─ EventRepository.cs
│ │ └─ EventSeeder.cs # 23 Cape Town events
│ └─ InMemory/ # in-memory stores & repos (Part 1)
│ ├─ IssueMemoryStore.cs
│ ├─ IssueRepository.cs
│ ├─ ServiceRequestMemoryStore.cs
│ ├─ ServiceRequestRepository.cs
│ ├─ UserMemoryStore.cs
│ ├─ UserRepository.cs
│ ├─ SeedData.cs # seeded users/issues for demo
│ └─ WorkQueueProcessor.cs
├─ Mapping/
│ ├─ AdminEventMapping.cs # AdminEvent → AdminEventRowVm
│ ├─ SelectListBuilder.cs # enum → dropdown options
│ └─ ViewModelMapping.cs # IssueSummary → IssueListRowVm, etc.
├─ Migrations/ # EF Core migrations
│ ├─ *_CreateAdminEvents.cs
│ └─ *_AddEventImages.cs
├─ Models/
│ ├─ Contracts/ # DTOs & summaries (boundary types)
│ ├─ Domain/ # AppUser, Issue, AdminEvent, Category...
│ └─ ViewModels/
│ ├─ Admin/ # AdminEventsVm, AdminEventFormVm, AdminEventRowVm
│ ├─ Common/ # SortOptionsVm, validation attributes
│ └─ Issues/ # IssueCreateVm, IssueListVm, RowVm
├─ Services/
│ ├─ Abstractions/ # IAuthService, IIssueService, IEventService...
│ ├─ Security/PasswordHasher.cs
│ ├─ AdminIssuesPageService.cs # composes IssueListVm + sorting
│ ├─ AdminIssueFlowService.cs # AJAX status/progress updates + bidirectional sync
│ ├─ AuthService.cs
│ ├─ EventService.cs # events CRUD with validation (Part 2)
│ ├─ EventRecommendationService.cs # personalised recommendations (Part 2)
│ ├─ EventNotificationQueue.cs # priority queue for reminders (Part 2)
│ ├─ EventNotificationProcessor.cs # background notification processing
│ ├─ EventCategoryClassifier.cs # automatic category detection
│ ├─ UserNotificationStore.cs # notification storage
│ ├─ IssueService.cs # includes bidirectional status-progress synchronisation
│ ├─ ServiceRequestService.cs # orchestrates BST/heap/graph algorithms (Part 3)
│ ├─ ServiceRequestFactory.cs # status-progress mapping utilities (Part 3)
│ └─ ServiceRequestSeed.cs # mirrors issues into service request store (Part 3)
├─ Views/
│ ├─ Account/ # Login, Register, Denied
│ ├─ Admin/ # Issues.cshtml (admin list), Events.cshtml (admin CRUD)
│ ├─ Events/ # Index.cshtml (upcoming/recent events, search, recommendations - Part 2)
│ ├─ Home/ # Index.cshtml (compact landing), Privacy
│ ├─ Issues/ # Create.cshtml (stepper + completion), Index.cshtml (My Issues)
│ ├─ ServiceRequest/ # Index, Details, Track (Part 3)
│ └─ Shared/ # _Layout.cshtml, _LayoutAuth.cshtml, partials
└─ Program.cs # DI, middleware, cookie auth
```

---

## 🎨 UI/UX Enhancements

The application includes a comprehensive suite of modern UI/UX enhancements for improved user experience:

### Toast Notification System (`toast.js` + `toast.css`)
- **Multi-variant notifications**: success, error, warning, info with distinct colours and icons
- **Auto-dismiss** with configurable timeout (default 5s)
- **Progress bar** showing time remaining
- **Stacked notifications** with smooth slide-in/fade-out animations
- **Accessible**: includes ARIA live regions for screen readers

### Button Enhancements (`button-utils.js` + `button-enhancements.css`)
- **Loading states**: spinner animation with optional "Loading..." text
- **Success states**: checkmark animation with green highlight
- **Error states**: X icon animation with red highlight
- **Auto-reset**: buttons return to normal state after 2 seconds
- **Disabled during loading**: prevents double-submission

### Form Validation (`form-validator.js` + `form-enhancements.css`)
- **Real-time validation**: instant feedback as users type
- **Character counters**: live count for text inputs and textareas
- **Password strength meter**: visual indicator with weak/medium/strong states
- **Custom validation messages**: contextual error messages below fields
- **Focus management**: automatic scroll to first error

### Empty States (`empty-states.css`)
- **Contextual messaging**: different messages for filters vs. no data
- **Action buttons**: clear calls-to-action to help users proceed
- **Icons and illustrations**: visual cues for better UX
- **Responsive design**: adapts to mobile and desktop

### Skeleton Loading (`skeleton-loading.css`)
- **Shimmer animations**: smooth pulse effect during data loading
- **Content-specific skeletons**: tables, cards, and text placeholders
- **Reduces perceived wait time**: users see structure immediately
- **Smooth transition**: fades into real content when loaded

### Bidirectional Status-Progress Synchronisation
- **Admin Issues page**: progress slider ↔ status dropdown synchronisation
- **No page reload**: all updates via AJAX with optimistic UI
- **Toast feedback**: confirms both synchronised values
- **Screen reader announcements**: accessible status updates
- **Mapping**:
  - New → 0%
  - Received → 20%
  - In Progress → 50%
  - Pending Review → 80%
  - Resolved → 100%
  - Archived → 100%

---

## 🔐 Authentication & Authorisation

- **Cookie-based auth** with role claims (`Admin` and standard user).
- Route guards with `[Authorize]` and `[Authorize(Roles = ...)]`.
- Smart redirects to keep admins out of login/register screens and to land them in the right dashboard.

---

## 🎯 How to Use (demo flow)

### Part 1: Issue Reporting
1. **Create**
   Go to **Create** → enter Location, Category, Description → (optional) attach photo/PDF → Submit.
   The page shows a small **stepper** + **completion** bar for engagement.

2. **My Issues**
   See your submissions with quick **search** and **status** filters.
   Each issue shows **Resolution**: New / progress bar / Resolved.

3. **Admin → Issues**
   Change the sort **algorithm/key/direction**, filter by category and status (all 6 workflow states).
   Update progress inline with the slider or change status with the dropdown—both sync automatically via **AJAX** with **toast notifications**.
   When you adjust the progress slider, the status dropdown updates automatically. When you change the status, the progress slider moves to match.
   Resolved rows turn **green** via CSS when progress hits 100%.

### Part 2: Local Events & Announcements
4. **Events (Citizens)**
   Navigate to **Events** → browse upcoming events grouped by date and recent events.
   Use **search** to filter by text, **category dropdown**, or **date range**.
   View **personalised recommendations** based on your search history (uses recommendation algorithm).
   Click any event card to see full details in a modal.

5. **Admin → Events**
   Create, edit, and delete municipal events with optional image uploads.
   Events are stored in SQL Server with automatic seeding of 23 Cape Town events (clean-ups, workshops, public meetings, etc.).
   Upload images up to 5MB in JPG/PNG/GIF/WebP formats.

### Part 3: Service Request Status
6. **Service Request Status (Citizens & Admin)**
   Go to **Service Request Status** from the navbar/home tile → view deterministic heap-ranked list output.
   Filter by **category** or **status**, open **Details** to inspect the seeded history timeline, or click **Track** to display the BFS traversal route and MST edges for the workflow graph.

---

## ⚙️ Configuration Notes

- **Hybrid architecture**: Issues/users use in-memory storage (Part 1), events use SQL Server (Part 2).
- **Connection string**: Uses LocalDB by default (`(localdb)\MSSQLLocalDB`). Configure in `appsettings.json`.
- **Migrations**: Run `Update-Database` before first run to create the events database.
- **Automatic seeding**: Events are seeded on startup if the database is empty (23 Cape Town events).
- **File uploads**: Event images stored in `wwwroot/uploads/events/` (max 5MB, image formats only).
- Static files: ensure `app.UseStaticFiles();` in `Program.cs`.
- Auth order: `UseAuthentication()` **before** `UseAuthorization()`.
- DI registrations: services, repositories, DbContext, and page services are added to the container.

---

## 🧩 NuGet Packages

| Package | Why |
|---|---|
| Microsoft.AspNetCore.Authentication.Cookies | Cookie sign-in/out |
| Microsoft.EntityFrameworkCore (9.0.9) | ORM for events management |
| Microsoft.EntityFrameworkCore.SqlServer (9.0.9) | SQL Server database provider |
| Microsoft.EntityFrameworkCore.Design (9.0.9) | Design-time EF Core tools |
| Microsoft.EntityFrameworkCore.Tools (9.0.9) | Package Manager Console commands |
| Microsoft.AspNetCore.Mvc.Razor.RuntimeCompilation (optional dev) | Hot-reload Razor in dev |

> Part 1 intentionally avoided databases to focus on structures/algorithms. Part 2 introduces EF Core for events whilst maintaining the custom algorithm implementations for issue sorting.

---

## 🛠 Troubleshooting

| Problem | Fix |
|---|---|
| Navbar shows **admin** on login page after restart | You're still signed in (cookie). Use **Logout** or an incognito window. |
| Progress updates only after reload | Ensure the Admin Issues page uses the included **AJAX** script (it posts with `Accept: application/json`). |
| CSS not applying on per-page views | Add `@RenderSection("Styles", required: false)` in `_Layout.cshtml` and keep files under `wwwroot/css`. |
| Sorting not changing | Check `SortOptionsVm` binding on the Admin form; ensure `IAdminIssuesPageService.GetAsync` uses the selected algorithm. |
| Database connection errors | Verify LocalDB is installed and running (`sqllocaldb info MSSQLLocalDB`). Check connection string in `appsettings.json`. |
| Migration errors in PMC | Ensure you've created the `CivicConnectDbContextFactory` and that your startup project is set correctly. |
| Events not seeding | Database may already contain events. Seeder only runs if the events table is empty. Delete the database to re-seed: `Drop-Database` then `Update-Database`. |
| Image uploads failing | Check that `wwwroot/uploads/events/` directory exists and is writable. Verify file size (5MB max) and format (JPG/PNG/GIF/WebP). |

---

## 🌟 Roadmap

- ✅ ~~Local events & announcements — bind the Events page to a store/repo and allow CRUD~~ (Completed in Part 2)
- ✅ ~~Service request status — show municipal ticket numbers & live updates~~ (Completed in Part 3)
- Map view — cluster issues and filter by suburb/ward
- Export/Share — CSV/PDF exports for admins
- Migrate issues to database — move from in-memory to EF Core for persistence

---

## 🎥 Demo Videos

### Part 1: Issue Reporting
Watch the Part 1 showcase on YouTube: **[CivicConnect – Part 1 Demo](https://youtu.be/7-63T_TAwyU)**

[![Watch Part 1](https://img.youtube.com/vi/7-63T_TAwyU/hqdefault.jpg)](https://youtu.be/7-63T_TAwyU)

### Part 2: Local Events & Announcements
Watch the Part 2 showcase on YouTube: **[CivicConnect – Part 2 Demo](https://youtu.be/ckdXYB2tfO8)**

[![Watch Part 2](https://img.youtube.com/vi/ckdXYB2tfO8/hqdefault.jpg)](https://youtu.be/ckdXYB2tfO8)

### Part 3: Service Request Status
Watch the Part 3 showcase on YouTube: **[CivicConnect – Part 3 Demo](https://youtu.be/BWZZPTeW_eM)**

[![Watch Part 3](https://img.youtube.com/vi/BWZZPTeW_eM/hqdefault.jpg)](https://youtu.be/BWZZPTeW_eM)
