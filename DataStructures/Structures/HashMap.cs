using DataStructures.Core;

namespace DataStructures.Structures;

/// <summary>
/// HASH MAP — O(1) average-case key lookup, insert, delete.
///
/// SR-ENGINEER NOTE — Why Hash Maps dominate:
/// The hash map is the single most useful data structure in practical programming.
/// When you need to answer "does X exist?" or "what is associated with X?"
/// in constant time, you reach for a hash map first and justify any other choice.
///
/// HOW IT WORKS — Three concepts to internalize:
///
/// 1. HASH FUNCTION: Maps a key to a bucket index (0..capacity-1).
///    A good hash function distributes keys uniformly across buckets.
///    GetHashCode() in .NET is the built-in — but note: it is NOT stable
///    across process restarts (by design, to prevent hash DoS attacks).
///    For persisted data, use a deterministic hash (SHA, FNV, xxHash).
///
/// 2. COLLISION: Two keys hash to the same bucket. Unavoidable by pigeonhole
///    principle. We use SEPARATE CHAINING: each bucket holds a LinkedList
///    of (key, value) pairs. Average chain length = load factor (n/capacity).
///    The alternative is OPEN ADDRESSING (linear probing) — better cache
///    behavior but harder to implement correctly. .NET's Dictionary<K,V>
///    uses open addressing with a more sophisticated probing scheme.
///
/// 3. LOAD FACTOR &amp; RESIZE: When n/capacity exceeds threshold (0.75 is standard),
///    we double capacity and rehash everything. This keeps average chain length ≤ 1,
///    preserving O(1) average case. Resize is O(n) but amortized over n insertions
///    gives O(1) amortized per insert.
///
/// WHY O(1) AVERAGE not O(1) GUARANTEED:
/// Worst case (all keys collide to one bucket) is O(n). In practice this only
/// happens with adversarial input or a terrible hash function.
///
/// NOTE: This HashMap is keyed on T for simplicity (T is both key and value).
/// A production map would be HashMap&lt;TKey, TValue&gt;. We keep it T-only to
/// honor the IDataCollection&lt;T&gt; interface contract.
///
/// COMPLEXITY SUMMARY:
///   Add      → O(1) average, O(n) worst (all collide)
///   Remove   → O(1) average
///   Contains → O(1) average  ← the whole point
///   Space    → O(n + capacity)
/// </summary>
public class HashMap<T> : IDataCollection<T> where T : IComparable<T>
{
    private const int InitialCapacity = 16;
    private const double LoadFactorThreshold = 0.75;

    // Each bucket is a linked list to handle collisions via chaining
    private LinkedList<T>[] _buckets;
    private int _count;

    public HashMap() => _buckets = new LinkedList<T>[InitialCapacity];

    public int Count => _count;

    /// <summary>
    /// Add item. If already present, no-op (set semantics).
    /// O(1) average. Triggers resize when load factor exceeded.
    /// </summary>
    public void Add(T item)
    {
        if (Contains(item)) return; // Set semantics: no duplicates

        EnsureCapacity();
        int index = GetBucketIndex(item);
        _buckets[index] ??= new LinkedList<T>(); // Lazy init bucket
        _buckets[index].AddLast(item);
        _count++;
    }

    /// <summary>
    /// Remove item. O(1) average.
    /// Returns the item for interface compatibility; throws if not found.
    /// </summary>
    public T Remove()
    {
        // IDataCollection.Remove() is ambiguous for a HashMap (remove what?).
        // For a set-style remove, use Remove(T item) below.
        throw new NotSupportedException("Use Remove(T item) for HashMap — no concept of 'primary' element.");
    }

    /// <summary>Remove a specific item. O(1) average.</summary>
    public bool Remove(T item)
    {
        int index = GetBucketIndex(item);
        var bucket = _buckets[index];
        if (bucket == null) return false;

        bool removed = bucket.Remove(item);
        if (removed) _count--;
        return removed;
    }

    /// <summary>
    /// O(1) average — compute hash, check one bucket's chain.
    /// This is what makes HashMap worth the memory overhead.
    /// </summary>
    public bool Contains(T item)
    {
        int index = GetBucketIndex(item);
        return _buckets[index]?.Contains(item) ?? false;
    }

    /// <summary>
    /// HashMap has no meaningful "primary" element so Peek throws.
    /// This exposes the impedance mismatch between a generic interface
    /// and structures that don't fit the Stack/Queue mental model.
    /// In production you'd have a more specific ISet&lt;T&gt; interface.
    /// </summary>
    public T Peek() => throw new NotSupportedException("HashMap has no ordering; Peek is undefined.");

    // -------------------------------------------------------------------------
    // Internal mechanics
    // -------------------------------------------------------------------------

    /// <summary>
    /// Map item to bucket index.
    /// Bitwise AND with (capacity-1) is equivalent to modulo for power-of-2 sizes
    /// and is faster (no division). We clear the sign bit to avoid negative indices.
    /// </summary>
    private int GetBucketIndex(T item) =>
        (item!.GetHashCode() & 0x7FFFFFFF) % _buckets.Length;

    /// <summary>
    /// Double capacity and rehash when load factor exceeded.
    /// All existing items must be rehashed — their bucket indices change
    /// because (hash % newCapacity) ≠ (hash % oldCapacity).
    /// </summary>
    private void EnsureCapacity()
    {
        if ((double)_count / _buckets.Length < LoadFactorThreshold) return;

        var oldBuckets = _buckets;
        _buckets = new LinkedList<T>[oldBuckets.Length * 2]; // Double capacity
        _count = 0;

        foreach (var bucket in oldBuckets)
            if (bucket != null)
                foreach (var item in bucket)
                    Add(item); // Rehash into new bucket layout
    }

    /// <summary>
    /// Expose load factor for diagnostics/testing.
    /// A load factor consistently near 1.0 means you should pre-size the map.
    /// </summary>
    public double LoadFactor => (double)_count / _buckets.Length;
}
