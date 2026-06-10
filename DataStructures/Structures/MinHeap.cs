using DataStructures.Core;

namespace DataStructures.Structures;

/// <summary>
/// MIN-HEAP — Always gives you the smallest element in O(1).
///
/// SR-ENGINEER NOTE — What makes a Heap special:
/// A heap is a complete binary tree stored in an array. "Complete" means every
/// level is fully filled except possibly the last, filled left-to-right.
/// This lets you store a tree in a flat array with zero pointers:
///   Parent of node i  → (i - 1) / 2
///   Left child of i   → 2i + 1
///   Right child of i  → 2i + 2
///
/// The HEAP PROPERTY (min-heap variant): every parent is ≤ both its children.
/// This does NOT mean the array is sorted — it only guarantees the root is minimum.
/// Siblings have no ordering relationship with each other.
///
/// The two core operations that maintain heap property:
///   HeapifyUp   — after Add, bubble new element UP until parent ≤ it
///   HeapifyDown — after Remove, sink root replacement DOWN until it ≤ both children
///
/// Production uses:
///   - Priority Queue foundation (this IS the standard PQ implementation)
///   - Dijkstra's shortest path — always process the closest unvisited node next
///   - A* pathfinding
///   - HeapSort (O(n log n) in-place sort with O(1) space)
///   - Median maintenance (two heaps: max-heap of lower half, min-heap of upper half)
///   - Top-K problems: "find the 10 smallest items in a stream of millions"
///
/// WHY NOT use a sorted array instead?
/// Sorted array: Insert O(n) to maintain sort, Remove O(1).
/// Heap: Insert O(log n), Remove O(log n).
/// For K operations, heap = O(K log n) vs sorted array = O(Kn). Heap wins at scale.
///
/// COMPLEXITY SUMMARY:
///   Add (heapify up)   → O(log n)
///   Remove min         → O(log n)
///   Peek min           → O(1)  ← this is the whole point
///   Contains           → O(n)  — heap gives no search guarantee beyond root
///   Build heap from n  → O(n)  — not O(n log n); Floyd's algorithm
///   Space              → O(n)
/// </summary>
public class MinHeap<T> : IDataCollection<T> where T : IComparable<T>
{
    private readonly List<T> _heap = new();

    public int Count => _heap.Count;

    /// <summary>
    /// Add item and restore heap property by bubbling up. O(log n).
    /// In the worst case the new item is the new minimum and travels
    /// from leaf to root — log n levels.
    /// </summary>
    public void Add(T item)
    {
        _heap.Add(item);          // Place at end (next available leaf position)
        HeapifyUp(_heap.Count - 1); // Bubble up until parent ≤ item
    }

    /// <summary>
    /// Remove and return the minimum (root). O(log n).
    ///
    /// The trick: don't shift the array (O(n)). Instead:
    ///   1. Swap root with the last leaf
    ///   2. Remove last (now the old root) — O(1)
    ///   3. Sink the new root down — O(log n)
    /// This is why heaps are stored in arrays: the swap trick only works
    /// because parent/child indices are arithmetic, not pointers.
    /// </summary>
    public T Remove()
    {
        if (IsEmpty) throw new InvalidOperationException("Heap is empty.");

        T min = _heap[0];
        int last = _heap.Count - 1;

        _heap[0] = _heap[last]; // Move last leaf to root
        _heap.RemoveAt(last);   // Drop old root
        HeapifyDown(0);         // Restore heap property from root down

        return min;
    }

    /// <summary>Root is always the minimum. O(1).</summary>
    public T Peek()
    {
        if (IsEmpty) throw new InvalidOperationException("Heap is empty.");
        return _heap[0];
    }

    /// <summary>
    /// O(n) linear scan — the heap property gives no search speedup
    /// beyond "the root is minimum." If you need O(1) lookup by value,
    /// combine with a dictionary (that's what PriorityDict does).
    /// </summary>
    public bool Contains(T item) => _heap.Contains(item);

    // -------------------------------------------------------------------------
    // Internal heap mechanics
    // -------------------------------------------------------------------------

    /// <summary>
    /// Bubble item at index UP until heap property restored.
    /// Compare with parent: if smaller, swap and continue upward.
    /// </summary>
    private void HeapifyUp(int index)
    {
        while (index > 0)
        {
            int parent = (index - 1) / 2;
            if (_heap[index].CompareTo(_heap[parent]) >= 0) break; // Heap property satisfied
            Swap(index, parent);
            index = parent;
        }
    }

    /// <summary>
    /// Sink item at index DOWN until heap property restored.
    /// Compare with both children: swap with the SMALLER child (keeps min at root).
    /// </summary>
    private void HeapifyDown(int index)
    {
        int count = _heap.Count;
        while (true)
        {
            int left  = 2 * index + 1;
            int right = 2 * index + 2;
            int smallest = index;

            if (left  < count && _heap[left].CompareTo(_heap[smallest])  < 0) smallest = left;
            if (right < count && _heap[right].CompareTo(_heap[smallest]) < 0) smallest = right;

            if (smallest == index) break; // Already smaller than both children

            Swap(index, smallest);
            index = smallest;
        }
    }

    private void Swap(int i, int j) => (_heap[i], _heap[j]) = (_heap[j], _heap[i]);

    // Expose internal array as read-only for testing/visualization
    public IReadOnlyList<T> InternalArray => _heap.AsReadOnly();
}
