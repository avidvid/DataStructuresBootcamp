using DataStructures.Structures;
using DataStructures.Custom;

// =============================================================================
// DATA STRUCTURES BOOTCAMP — Demo App
// Task Scheduler: A realistic scenario that touches every structure naturally.
// =============================================================================
//
// SR-ENGINEER NOTE — Why this demo?
// Contrived demos ("add 1,2,3 to a stack, pop them") teach nothing about
// when to USE each structure. A task scheduler is a real production system
// that genuinely needs different structures for different subproblems.
// Pay attention to WHY each structure is chosen for each role.

Console.WriteLine("=== DATA STRUCTURES BOOTCAMP ===\n");

// -------------------------------------------------------------------------
// 1. STACK — Undo/Redo history
// -------------------------------------------------------------------------
Console.WriteLine("--- STACK: Undo/Redo ---");
var actionHistory = new Stack<string>();
string[] actions = { "Create file", "Edit line 5", "Rename variable", "Add method" };

foreach (var action in actions)
{
    actionHistory.Push(action);
    Console.WriteLine($"  Did: {action}");
}

Console.WriteLine($"  Undoing: {actionHistory.Pop()}");
Console.WriteLine($"  Undoing: {actionHistory.Pop()}");
Console.WriteLine($"  History depth: {actionHistory.Count}");

// -------------------------------------------------------------------------
// 2. QUEUE — Request processing (FIFO fairness)
// -------------------------------------------------------------------------
Console.WriteLine("\n--- QUEUE: Request Processing ---");
var requestQueue = new Queue<string>();
string[] requests = { "User-A", "User-B", "User-C", "User-D" };

foreach (var req in requests) requestQueue.Enqueue(req);

Console.WriteLine($"  Queue depth: {requestQueue.Count}");
while (!requestQueue.IsEmpty)
    Console.WriteLine($"  Processing request from: {requestQueue.Dequeue()}");

// -------------------------------------------------------------------------
// 3. MIN-HEAP — Finding shortest processing times
// -------------------------------------------------------------------------
Console.WriteLine("\n--- MIN-HEAP: Job Scheduling by Duration ---");
var jobDurations = new MinHeap<int>();
int[] durations = { 45, 12, 67, 3, 28, 9, 55 };

foreach (var d in durations) jobDurations.Add(d);

Console.Write("  Processing jobs shortest-first: ");
while (!jobDurations.IsEmpty)
    Console.Write($"{jobDurations.Remove()}ms ");
Console.WriteLine();

// -------------------------------------------------------------------------
// 4. HASHMAP — Fast username lookup / deduplication
// -------------------------------------------------------------------------
Console.WriteLine("\n--- HASHMAP: Active Session Tracking ---");
var activeSessions = new HashMap<string>();
string[] users = { "alice", "bob", "carol", "alice", "dave", "bob" }; // Duplicates

foreach (var user in users) activeSessions.Add(user);

Console.WriteLine($"  Unique active users: {activeSessions.Count} (from {users.Length} login events)");
Console.WriteLine($"  'alice' is active: {activeSessions.Contains("alice")}");
activeSessions.Remove("bob");
Console.WriteLine($"  After bob logs out — 'bob' is active: {activeSessions.Contains("bob")}");

// -------------------------------------------------------------------------
// 5. BINARY SEARCH TREE — Sorted user IDs with range queries
// -------------------------------------------------------------------------
Console.WriteLine("\n--- BST: Sorted User ID Registry ---");
var userIds = new BinarySearchTree<int>();
int[] ids = { 5042, 1001, 8834, 3317, 6621, 2205, 9001 };

foreach (var id in ids) userIds.Add(id);

Console.Write("  All IDs in sorted order: ");
foreach (var id in userIds.InOrder()) Console.Write($"{id} ");
Console.WriteLine();
Console.WriteLine($"  Contains ID 3317: {userIds.Contains(3317)}");
Console.WriteLine($"  Contains ID 9999: {userIds.Contains(9999)}");

// -------------------------------------------------------------------------
// 6. TRIE — Autocomplete for command search
// -------------------------------------------------------------------------
Console.WriteLine("\n--- TRIE: Command Autocomplete ---");
var commandIndex = new Trie();
string[] commands = {
    "deploy", "deploy-staging", "deploy-production",
    "rollback", "rollback-db",
    "restart", "restart-service",
    "status", "start", "stop"
};

foreach (var cmd in commands) commandIndex.Insert(cmd);

string prefix = "dep";
Console.WriteLine($"  Commands starting with '{prefix}':");
foreach (var cmd in commandIndex.GetWordsWithPrefix(prefix))
    Console.WriteLine($"    {cmd}");

prefix = "re";
Console.WriteLine($"  Commands starting with '{prefix}':");
foreach (var cmd in commandIndex.GetWordsWithPrefix(prefix))
    Console.WriteLine($"    {cmd}");

// -------------------------------------------------------------------------
// 7. GRAPH — Service dependency topology + BFS shortest path
// -------------------------------------------------------------------------
Console.WriteLine("\n--- GRAPH: Microservice Dependency Map ---");
var serviceGraph = new Graph<string>(isDirected: true);
serviceGraph.AddEdge("API-Gateway", "Auth-Service");
serviceGraph.AddEdge("API-Gateway", "User-Service");
serviceGraph.AddEdge("User-Service", "Database");
serviceGraph.AddEdge("Auth-Service", "Cache");
serviceGraph.AddEdge("Auth-Service", "Database");
serviceGraph.AddEdge("Notification-Service", "User-Service");

Console.Write("  BFS from API-Gateway: ");
foreach (var svc in serviceGraph.BFS("API-Gateway")) Console.Write($"{svc} → ");
Console.WriteLine();

var path = serviceGraph.ShortestPath("API-Gateway", "Database");
Console.Write("  Shortest path to Database: ");
Console.WriteLine(string.Join(" → ", path ?? new List<string>()));

Console.WriteLine($"  Has circular dependency: {serviceGraph.HasCycle()}");

// -------------------------------------------------------------------------
// 8. PRIORITY DICT — The star: dynamic task reprioritization
// -------------------------------------------------------------------------
Console.WriteLine("\n--- PRIORITY DICT: Dynamic Task Scheduler ---");
var scheduler = new PriorityDict<string, int>();

// Priority 1 = most urgent, 10 = least urgent
scheduler.Enqueue("Write quarterly report",  8);
scheduler.Enqueue("Fix production bug",      2);
scheduler.Enqueue("Code review",             5);
scheduler.Enqueue("Team standup",            4);
scheduler.Enqueue("Deploy hotfix",           3);

Console.WriteLine("  Initial queue (most urgent first):");
foreach (var (key, priority) in scheduler.GetAllOrdered())
    Console.WriteLine($"    [{priority}] {key}");

// A new P0 incident comes in — reprioritize
Console.WriteLine("\n  *** P0 INCIDENT: Database outage! Reprioritizing... ***");
scheduler.UpdatePriority("Fix production bug", 1);
scheduler.Enqueue("Page on-call engineer", 1);

Console.WriteLine("\n  Processing tasks in priority order:");
while (scheduler.Count > 0)
{
    var (task, priority) = scheduler.Dequeue();
    Console.WriteLine($"    [{priority}] Executing: {task}");
}

Console.WriteLine("\n=== BOOTCAMP COMPLETE ===");
