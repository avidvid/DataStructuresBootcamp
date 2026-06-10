namespace DataStructures.Core;

/// <summary>
/// The unified contract for every data structure in this library.
///
/// SR-ENGINEER NOTE — Why a shared interface?
/// This is the "program to an interface, not an implementation" principle from
/// the Gang of Four. The power is not in reusing code — it's in substitutability.
/// A method that accepts IDataCollection<T> can work with a Stack, a Heap, or a
/// custom PriorityDict without knowing which one it has. This is the Open/Closed
/// Principle: your consuming code is open for extension (swap the structure) but
/// closed for modification (no if/switch on type).
///
/// In production you'd see this pattern in:
///   - IEnumerable<T> — every collection in .NET honors it
///   - ILogger — you swap file/console/cloud without changing callers
///   - Repository pattern — swap SQL/Mongo/in-memory behind one interface
///
/// TRADEOFF: A shared interface forces a lowest-common-denominator surface.
/// Not every structure has a meaningful "Update" — a pure Stack doesn't.
/// We handle this by making Update optional (throws NotSupportedException by default)
/// rather than polluting every implementation with a fake override.
/// </summary>
/// <typeparam name="T">The element type. Constrained to IComparable so ordered
/// structures (Heap, BST) can compare elements without extra comparer plumbing.</typeparam>
public interface IDataCollection<T> where T : IComparable<T>
{
    /// <summary>
    /// Add an element to the collection.
    /// Each structure defines what "add" means for its own ordering/shape invariant.
    /// O(?) — varies by implementation; documented on each concrete class.
    /// </summary>
    void Add(T item);

    /// <summary>
    /// Remove and return the structure's "primary" element.
    /// For Stack: top. For Queue: front. For Heap: min or max root.
    /// Throws InvalidOperationException on empty — not returning null/default,
    /// because silent failure is a production bug waiting to happen.
    /// </summary>
    T Remove();

    /// <summary>
    /// Inspect the primary element without removing it.
    /// Critical distinction from Remove: read-only, no state change.
    /// Useful in tight loops where you need to check before committing to a pop.
    /// </summary>
    T Peek();

    /// <summary>
    /// O(n) linear scan by default. Structures with O(1) or O(log n) lookup
    /// (HashMap, BST) override this with their fast path.
    /// </summary>
    bool Contains(T item);

    /// <summary>
    /// Logical count of elements. Always O(1) — every structure tracks this
    /// with a private field, never recomputes by walking the structure.
    /// </summary>
    int Count { get; }

    /// <summary>
    /// Convenience wrapper over Count. Do not override — derived from Count.
    /// </summary>
    bool IsEmpty => Count == 0;

    /// <summary>
    /// Optional — only meaningful for structures where an element's value
    /// can change in-place (e.g., PriorityDict key reprioritization).
    /// Default throws NotSupportedException so callers fail fast and loudly
    /// instead of silently doing nothing.
    /// </summary>
    void Update(T oldItem, T newItem) =>
        throw new NotSupportedException($"{GetType().Name} does not support in-place Update.");
}
