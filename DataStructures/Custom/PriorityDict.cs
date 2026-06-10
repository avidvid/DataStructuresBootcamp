namespace DataStructures.Custom;

/// <summary>
/// PRIORITY DICT — Heap + HashMap fusion. The structure neither gives you alone.
///
/// SR-ENGINEER NOTE — THE PROBLEM THIS SOLVES:
///
/// A standard Min-Heap gives you: O(1) peek at minimum, O(log n) insert/remove.
/// BUT: no O(1) lookup by key. If you need to UPDATE an existing item's priority,
/// you have to find it first — O(n) scan, then O(log n) re-heap. Total: O(n).
///
/// A standard HashMap gives you: O(1) lookup by key.
/// BUT: no concept of ordering or priority.
///
/// THE FUSION:
/// PriorityDict maintains BOTH simultaneously:
///   - A Min-Heap of (priority, key) tuples for O(log n) extract-min
///   - A Dictionary mapping key → current priority for O(1) lookup and validity check
///
/// This enables UPDATE (reprioritization) in O(log n) using LAZY DELETION:
/// Instead of finding and removing the old heap entry (O(n)),
/// we mark it as stale in the dictionary and insert a new entry.
/// When we pop from the heap, we check if the entry is current —
/// if not (stale), we discard it and pop again.
/// This is the same technique used in Dijkstra's algorithm implementations.
///
/// REAL-WORLD APPLICATIONS:
///   - Dijkstra's shortest path — update distances as we find shorter routes
///   - A* pathfinding — update f-scores as heuristic refines
///   - Job schedulers — reprioritize tasks based on wait time or urgency
///   - Bandwidth allocation — dynamically reweight network flows
///   - Event simulation — reschedule events with updated times
///
/// THE TUPLE BACKBONE — (Priority, Key):
/// C# ValueTuple (priority, key) is stored in the heap.
/// ValueTuple is a struct — stack allocated, no heap pointer, cache-friendly.
/// Compare to a class-based Pair: 16+ bytes of object header vs just the data.
/// For a heap with millions of entries, this matters.
///
/// LAZY DELETION TRADEOFF:
/// Stale entries accumulate in the heap until they're popped. In the worst case
/// (update every item once without any peek/pop) the heap has 2n entries.
/// Space: O(n) amortized, O(n * update_frequency) worst case.
/// This is acceptable in practice — stale entries are cleaned up organically.
/// An alternative is "decrease-key" which requires a Fibonacci heap (complex,
/// rarely worth it in practice despite better theoretical bounds).
///
/// COMPLEXITY:
///   Enqueue          → O(log n)
///   Dequeue (min)    → O(log n) amortized (lazy deletion may do multiple pops)
///   Peek             → O(1) amortized
///   UpdatePriority   → O(log n) — insert new, mark old stale
///   ContainsKey      → O(1)
///   GetPriority      → O(1)
///   Space            → O(n) amortized
/// </summary>
public class PriorityDict<TKey, TPriority>
    where TKey : notnull
    where TPriority : IComparable<TPriority>
{
    // The heap stores (priority, key) tuples.
    // ValueTuple comparison: first by TPriority, then by TKey if priorities equal.
    private readonly List<(TPriority Priority, TKey Key)> _heap = new();

    // Ground truth: maps key → its CURRENT valid priority.
    // If a heap entry's priority doesn't match this, it's stale (lazy-deleted).
    private readonly Dictionary<TKey, TPriority> _keyToPriority = new();

    public int Count => _keyToPriority.Count; // Dictionary is always authoritative for count

    /// <summary>
    /// Enqueue a new key with given priority. O(log n).
    /// Throws if key already exists — use UpdatePriority to change existing keys.
    /// </summary>
    public void Enqueue(TKey key, TPriority priority)
    {
        if (_keyToPriority.ContainsKey(key))
            throw new InvalidOperationException($"Key '{key}' already exists. Use UpdatePriority to change it.");

        _keyToPriority[key] = priority;
        HeapPush((priority, key));
    }

    /// <summary>
    /// Remove and return the key with the lowest priority value. O(log n) amortized.
    /// Lazy deletion: discard stale heap entries before returning.
    /// </summary>
    public (TKey Key, TPriority Priority) Dequeue()
    {
        if (Count == 0) throw new InvalidOperationException("PriorityDict is empty.");

        while (_heap.Count > 0)
        {
            var (heapPriority, heapKey) = HeapPop();

            // Check if this entry is current (not stale from a previous UpdatePriority)
            if (_keyToPriority.TryGetValue(heapKey, out var currentPriority) &&
                currentPriority.CompareTo(heapPriority) == 0)
            {
                // Valid entry — remove from dictionary and return
                _keyToPriority.Remove(heapKey);
                return (heapKey, heapPriority);
            }
            // Stale entry — discard and continue (this is the lazy deletion)
        }

        throw new InvalidOperationException("PriorityDict is empty after draining stale entries.");
    }

    /// <summary>
    /// Peek at minimum without removing. O(1) amortized (skips stale entries).
    /// </summary>
    public (TKey Key, TPriority Priority) Peek()
    {
        if (Count == 0) throw new InvalidOperationException("PriorityDict is empty.");

        // Drain stale entries from heap top without removing from dictionary
        while (_heap.Count > 0)
        {
            var (heapPriority, heapKey) = _heap[0];
            if (_keyToPriority.TryGetValue(heapKey, out var currentPriority) &&
                currentPriority.CompareTo(heapPriority) == 0)
                return (heapKey, heapPriority); // Valid top entry

            HeapPop(); // Discard stale top
        }

        throw new InvalidOperationException("No valid entries remain.");
    }

    /// <summary>
    /// Update priority of an existing key. O(log n).
    /// The "lazy" trick: insert new (priority, key) into heap,
    /// update dictionary to new priority. The old heap entry becomes stale
    /// and will be discarded on next pop.
    /// This is the operation that justifies this entire structure.
    /// </summary>
    public void UpdatePriority(TKey key, TPriority newPriority)
    {
        if (!_keyToPriority.ContainsKey(key))
            throw new KeyNotFoundException($"Key '{key}' not found.");

        // Overwrite in dictionary — old heap entry is now stale
        _keyToPriority[key] = newPriority;

        // Push new valid entry — old entry will be silently discarded on pop
        HeapPush((newPriority, key));
    }

    /// <summary>O(1) key existence check via dictionary.</summary>
    public bool ContainsKey(TKey key) => _keyToPriority.ContainsKey(key);

    /// <summary>O(1) priority lookup — the advantage over a bare heap.</summary>
    public TPriority GetPriority(TKey key) =>
        _keyToPriority.TryGetValue(key, out var p) ? p
        : throw new KeyNotFoundException($"Key '{key}' not found.");

    /// <summary>
    /// Remove a specific key. O(log n) — lazy deletion marks it invalid.
    /// We don't remove from the heap; the dictionary removal makes the
    /// heap entry stale, which gets cleaned up on next pop.
    /// </summary>
    public bool Remove(TKey key) => _keyToPriority.Remove(key);

    // -------------------------------------------------------------------------
    // Min-heap mechanics on (TPriority, TKey) tuples
    // -------------------------------------------------------------------------

    private void HeapPush((TPriority, TKey) item)
    {
        _heap.Add(item);
        HeapifyUp(_heap.Count - 1);
    }

    private (TPriority, TKey) HeapPop()
    {
        var min = _heap[0];
        int last = _heap.Count - 1;
        _heap[0] = _heap[last];
        _heap.RemoveAt(last);
        if (_heap.Count > 0) HeapifyDown(0);
        return min;
    }

    private void HeapifyUp(int i)
    {
        while (i > 0)
        {
            int parent = (i - 1) / 2;
            if (Compare(_heap[i], _heap[parent]) >= 0) break;
            (_heap[i], _heap[parent]) = (_heap[parent], _heap[i]);
            i = parent;
        }
    }

    private void HeapifyDown(int i)
    {
        int n = _heap.Count;
        while (true)
        {
            int left = 2 * i + 1, right = 2 * i + 2, smallest = i;
            if (left  < n && Compare(_heap[left],  _heap[smallest]) < 0) smallest = left;
            if (right < n && Compare(_heap[right], _heap[smallest]) < 0) smallest = right;
            if (smallest == i) break;
            (_heap[i], _heap[smallest]) = (_heap[smallest], _heap[i]);
            i = smallest;
        }
    }

    /// <summary>
    /// Compare tuples by priority first.
    /// If priorities are equal, the key order is arbitrary (not meaningful for ordering).
    /// In production you might want a secondary sort key for deterministic tie-breaking.
    /// </summary>
    private static int Compare((TPriority Priority, TKey Key) a, (TPriority Priority, TKey Key) b) =>
        a.Priority.CompareTo(b.Priority);

    /// <summary>Expose all valid entries sorted by priority. O(n log n).</summary>
    public IEnumerable<(TKey Key, TPriority Priority)> GetAllOrdered() =>
        _keyToPriority.OrderBy(kv => kv.Value).Select(kv => (kv.Key, kv.Value));
}
