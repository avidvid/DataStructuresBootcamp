namespace DataStructures.Structures;

/// <summary>
/// GRAPH — General-purpose relationship modeling structure.
///
/// SR-ENGINEER NOTE — Graphs are everywhere in production:
///   - Social networks: users = nodes, friendships = edges
///   - Dependency resolution: npm/NuGet packages = nodes, deps = directed edges
///   - Microservice topology: services = nodes, API calls = directed edges
///   - Road/flight networks: locations = nodes, routes = weighted edges
///   - Git history: commits = nodes, parent pointers = directed edges
///
/// REPRESENTATION CHOICE — Adjacency List vs Adjacency Matrix:
///
///   Adjacency Matrix: 2D array, matrix[i][j] = true if edge i→j.
///   - Edge existence: O(1)
///   - All neighbors of a node: O(V) — scan entire row even if sparse
///   - Space: O(V²) — terrible for sparse graphs (most real graphs are sparse)
///
///   Adjacency List: Dictionary mapping each node to its neighbor list.
///   - Edge existence: O(degree) — scan neighbor list
///   - All neighbors of a node: O(degree) — direct iteration
///   - Space: O(V + E) — proportional to actual edges, not V²
///
///   We use adjacency list. For a graph with 1M nodes and 5M edges,
///   adjacency matrix = 1TB; adjacency list = ~40MB. No contest in practice.
///
/// BFS vs DFS — when to use which:
///   BFS (Queue-based): Explores level by level. Use when you need SHORTEST PATH
///   (unweighted). "What's the minimum number of hops between A and B?"
///   "Find all nodes within 2 degrees of separation."
///
///   DFS (Stack/recursion-based): Explores as deep as possible before backtracking.
///   Use for: cycle detection, topological sort, connected components,
///   maze solving, detecting if a path EXISTS (regardless of length).
///
/// COMPLEXITY (V = vertices, E = edges):
///   Add vertex   → O(1)
///   Add edge     → O(1)
///   BFS/DFS      → O(V + E) — visit every vertex and every edge once
///   Space        → O(V + E)
/// </summary>
public class Graph<T> where T : notnull
{
    // Adjacency list: each node maps to its set of neighbors
    private readonly Dictionary<T, HashSet<T>> _adjacencyList = new();
    private readonly bool _isDirected;

    /// <param name="isDirected">
    /// True = directed graph (edges have direction: A→B ≠ B→A).
    /// False = undirected (A-B means both A→B and B→A exist).
    /// Most social graphs are undirected. Dependency graphs are directed.
    /// </param>
    public Graph(bool isDirected = false) => _isDirected = isDirected;

    public int VertexCount => _adjacencyList.Count;
    public int EdgeCount => _adjacencyList.Values.Sum(neighbors => neighbors.Count) / (_isDirected ? 1 : 2);

    /// <summary>Add a vertex with no edges. O(1).</summary>
    public void AddVertex(T vertex)
    {
        _adjacencyList.TryAdd(vertex, new HashSet<T>());
    }

    /// <summary>
    /// Add an edge between two vertices.
    /// Auto-creates vertices if they don't exist (convenience over strictness here).
    /// In production you might want to enforce vertices exist first.
    /// </summary>
    public void AddEdge(T from, T to)
    {
        AddVertex(from);
        AddVertex(to);

        _adjacencyList[from].Add(to);
        if (!_isDirected)
            _adjacencyList[to].Add(from); // Undirected: add both directions
    }

    /// <summary>Get all neighbors of a vertex. O(1) lookup + O(degree) to iterate.</summary>
    public IEnumerable<T> GetNeighbors(T vertex)
    {
        if (!_adjacencyList.TryGetValue(vertex, out var neighbors))
            throw new KeyNotFoundException($"Vertex '{vertex}' not in graph.");
        return neighbors;
    }

    /// <summary>
    /// BFS — Breadth-First Search. O(V + E).
    ///
    /// Uses a Queue (FIFO) to process nodes level by level.
    /// The visited set prevents revisiting — critical for cyclic graphs,
    /// otherwise BFS loops forever.
    ///
    /// Returns nodes in BFS order — if you want shortest path distances,
    /// track depth per node (see ShortestPath below).
    /// </summary>
    public IEnumerable<T> BFS(T start)
    {
        if (!_adjacencyList.ContainsKey(start))
            throw new KeyNotFoundException($"Start vertex '{start}' not in graph.");

        var visited = new HashSet<T>();
        var queue = new System.Collections.Generic.Queue<T>();

        visited.Add(start);
        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            T current = queue.Dequeue();
            yield return current;

            foreach (var neighbor in _adjacencyList[current])
            {
                if (visited.Add(neighbor)) // Add returns false if already present
                    queue.Enqueue(neighbor);
            }
        }
    }

    /// <summary>
    /// DFS — Depth-First Search. O(V + E).
    ///
    /// Iterative using explicit stack — avoids call stack overflow
    /// on graphs with depth in the tens of thousands.
    /// Note: iterative DFS visit order differs slightly from recursive DFS
    /// because the stack reverses neighbor processing order.
    /// </summary>
    public IEnumerable<T> DFS(T start)
    {
        if (!_adjacencyList.ContainsKey(start))
            throw new KeyNotFoundException($"Start vertex '{start}' not in graph.");

        var visited = new HashSet<T>();
        var stack = new System.Collections.Generic.Stack<T>();

        stack.Push(start);

        while (stack.Count > 0)
        {
            T current = stack.Pop();
            if (!visited.Add(current)) continue; // Already visited (stacks can have duplicates)
            yield return current;

            foreach (var neighbor in _adjacencyList[current])
                if (!visited.Contains(neighbor))
                    stack.Push(neighbor);
        }
    }

    /// <summary>
    /// Shortest path (unweighted) via BFS. O(V + E).
    /// For weighted graphs, use Dijkstra's (needs a priority queue).
    ///
    /// BFS guarantees that the first time you reach a node,
    /// you've found the shortest path — because BFS explores by distance layers.
    /// </summary>
    public List<T>? ShortestPath(T start, T end)
    {
        if (!_adjacencyList.ContainsKey(start) || !_adjacencyList.ContainsKey(end))
            return null;

        // Track how we arrived at each node (for path reconstruction)
        var parent = new Dictionary<T, T?> { [start] = default };
        var queue = new System.Collections.Generic.Queue<T>();
        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            T current = queue.Dequeue();
            if (current!.Equals(end)) break;

            foreach (var neighbor in _adjacencyList[current])
            {
                if (!parent.ContainsKey(neighbor))
                {
                    parent[neighbor] = current;
                    queue.Enqueue(neighbor);
                }
            }
        }

        if (!parent.ContainsKey(end)) return null; // No path exists

        // Reconstruct path by walking parent pointers backward
        var path = new List<T>();
        T? node = end;
        while (node != null && !node.Equals(default(T)))
        {
            path.Add(node);
            parent.TryGetValue(node, out node);
        }
        path.Reverse();
        return path;
    }

    /// <summary>
    /// Detect cycles using DFS with three-color marking:
    ///   White (0) = unvisited
    ///   Gray  (1) = in current DFS path (recursion stack)
    ///   Black (2) = fully processed
    ///
    /// A back edge (gray→gray) indicates a cycle.
    /// This is the standard algorithm for directed graph cycle detection.
    /// For undirected graphs, any revisited node that isn't the parent = cycle.
    /// </summary>
    public bool HasCycle()
    {
        var color = new Dictionary<T, int>();
        foreach (var vertex in _adjacencyList.Keys)
            color[vertex] = 0; // White

        foreach (var vertex in _adjacencyList.Keys)
            if (color[vertex] == 0 && DFSCycleCheck(vertex, color))
                return true;

        return false;
    }

    private bool DFSCycleCheck(T vertex, Dictionary<T, int> color)
    {
        color[vertex] = 1; // Gray — currently in DFS stack

        foreach (var neighbor in _adjacencyList[vertex])
        {
            if (color[neighbor] == 1) return true;  // Back edge = cycle
            if (color[neighbor] == 0 && DFSCycleCheck(neighbor, color)) return true;
        }

        color[vertex] = 2; // Black — fully processed
        return false;
    }
}
