# Data Structures Bootcamp (C#)

A senior-engineer-level refresher covering fundamental and advanced data structures, implemented in C# with full xUnit test coverage and real-world commentary.

---

## Solution Structure

```
DataStructuresBootcamp.sln
├── DataStructures/              # Class Library (.NET 8)
│   ├── Core/
│   │   └── IDataCollection.cs   # Unified generic interface
│   ├── Structures/
│   │   ├── Stack.cs             # LIFO — undo/redo, DFS, call stack modeling
│   │   ├── Queue.cs             # FIFO — BFS, message queues, request buffers
│   │   ├── MinHeap.cs           # Priority extraction — Dijkstra, top-K, scheduling
│   │   ├── BinarySearchTree.cs  # Ordered set — range queries, sorted iteration
│   │   ├── HashMap.cs           # O(1) lookup — deduplication, caching, indexing
│   │   ├── Trie.cs              # Prefix tree — autocomplete, IP routing, spell check
│   │   └── Graph.cs             # BFS, DFS, shortest path, cycle detection
│   └── Custom/
│       └── PriorityDict.cs      # Heap + HashMap fusion — dynamic reprioritization
│
├── DataStructures.App/          # Console app demo (task scheduler scenario)
└── DataStructures.Tests/        # xUnit test project
    ├── StackTests.cs
    ├── HeapAndPriorityDictTests.cs
    └── StructureTests.cs        # BST, HashMap, Trie, Graph
```

---

## Getting Started

### Prerequisites
- Visual Studio 2022 (v17+)
- .NET 8 SDK

### Open the Solution
```
File → Open → Project/Solution → DataStructuresBootcamp.sln
```

### Run the Demo App
Set `DataStructures.App` as startup project, then hit F5.

### Run All Tests
```
Test → Run All Tests  (or Ctrl+R, A)
```
Or via CLI:
```bash
dotnet test
```

---

## The Design Decision: Why One Interface?

`IDataCollection<T>` enforces a shared contract across all structures:

```csharp
void Add(T item);
T    Remove();
T    Peek();
bool Contains(T item);
int  Count { get; }
bool IsEmpty { get; }      // default interface implementation
void Update(T old, T new); // optional — throws NotSupportedException by default
```

This is the **Open/Closed Principle** in practice. Consuming code that accepts `IDataCollection<T>` is open for extension (swap Stack for PriorityQueue) but closed for modification (no `if (x is Stack)` checks). You see this everywhere in .NET: `IEnumerable<T>`, `ILogger`, the repository pattern.

---

## Complexity Cheat Sheet

| Structure     | Add       | Remove    | Peek  | Contains | Notes                              |
|---------------|-----------|-----------|-------|----------|------------------------------------|
| Stack         | O(1) amrt | O(1)      | O(1)  | O(n)     | Amortized due to array resize      |
| Queue         | O(1)      | O(1)      | O(1)  | O(n)     | LinkedList — O(1) both ends        |
| MinHeap       | O(log n)  | O(log n)  | O(1)  | O(n)     | Peek is the whole point            |
| BST           | O(log n)* | O(log n)* | O(log n)* | O(log n)* | *Balanced only; O(n) if skewed |
| HashMap       | O(1) avg  | O(1) avg  | N/A   | O(1) avg | O(n) worst case (all collide)      |
| Trie          | O(k)      | O(k)      | N/A   | O(k)     | k = string length                  |
| Graph (BFS/DFS)| O(1)     | O(1)      | N/A   | O(V+E)   | Traversal = O(V+E)                 |
| PriorityDict  | O(log n)  | O(log n)  | O(1)  | O(1)     | O(1) via dictionary; O(log n) heap |

---

## The Custom Structure: PriorityDict

The novel structure in this project. Neither a heap nor a dictionary gives you:
- **O(log n) extract-min**
- **O(1) key lookup**
- **O(log n) reprioritization**

`PriorityDict<TKey, TPriority>` achieves all three by fusing a min-heap of `(priority, key)` tuples with a `Dictionary<TKey, TPriority>`. It uses **lazy deletion** to handle reprioritization without O(n) heap scans.

```csharp
var scheduler = new PriorityDict<string, int>();
scheduler.Enqueue("deploy", 5);
scheduler.Enqueue("fix-bug", 3);
scheduler.UpdatePriority("deploy", 1); // O(log n) — now most urgent
scheduler.Dequeue(); // → "deploy"
```

Real-world uses: Dijkstra's algorithm, A* pathfinding, job schedulers, bandwidth allocation.

---

## Testing Philosophy

Tests validate **behavior (contract)**, not implementation. A test that inspects `_data[0]` is coupled to implementation details — swap the internal array for a linked list and it breaks. A test that asserts `Pop()` returns last-pushed item tests the contract and survives any refactor.

Three test categories per structure:
1. **Happy path** — correct behavior under normal usage
2. **Boundary conditions** — empty, single element, duplicates, large N
3. **Error conditions** — explicit `InvalidOperationException` on misuse

FluentAssertions is used throughout for readable, self-documenting test code.

---

## GitHub Setup

```bash
git init
git add .
git commit -m "Initial commit: data structures bootcamp"
gh repo create DataStructuresBootcamp --public
git push -u origin main
```

Or via Visual Studio: Git → Create Git Repository.

---

## Extending This Project

Good next exercises at the sr level:
- **AVL Tree** — add self-balancing rotations to `BinarySearchTree`
- **LRU Cache** — `HashMap` + `Doubly-LinkedList` for O(1) eviction
- **Bloom Filter** — probabilistic set membership (space-efficient, false-positive tradeoff)
- **Skip List** — probabilistic alternative to balanced BST
- **Weighted Graph** — add edge weights, implement Dijkstra's using `PriorityDict`
